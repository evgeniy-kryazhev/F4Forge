"""Extract the versioned SDK output contract from a legacy generator run."""

import argparse
import gzip
import json
import re
from pathlib import Path


REGISTRATION = re.compile(r'^    registry\.Register\("([^"\r\n]+)"', re.MULTILINE)
MANAGED_CALL = re.compile(r'(\bBridge\.Invoke(?:Void|Value|<[^>]+>)?\()"([^"\r\n]+)"')
EVENT_BINDING = re.compile(r'^template <> struct EventBinding<(.+)> \{', re.MULTILINE)


def describe_data(route, statement):
    target, _, operation = route.rpartition(".")
    owner, _, field = target.rpartition("::")
    prefix = f'    registry.Register("{route}", bindings::Call<'
    if operation == "address":
        if statement == prefix + f"+[]() {{ return std::addressof(::{target}); }}>);":
            return {"route": route, "operation": "StaticAddress"}
        if statement == prefix + f"+[]({owner}& self) -> const volatile void* {{ return std::addressof(self.{field}); }}, {owner}&>);":
            return {"route": route, "operation": "Address"}
    if operation == "get" and statement == prefix + f"+[]({owner}& self) {{ return self.{field}; }}, {owner}&>);":
        return {"route": route, "operation": "Get"}
    if operation == "set":
        setter = re.escape(prefix + f"+[]({owner}& self, ") + r"(?P<type>.+)"
        setter += re.escape(f" value) {{ self.{field} = value; }}, {owner}&, ") + r"(?P=type)>\);"
        match = re.fullmatch(setter, statement)
        if match:
            return {"route": route, "operation": "Set", "valueType": match["type"]}
    return None


def managed_recipe(name, source, methods):
    parts = []
    position = 0
    for call in MANAGED_CALL.finditer(source):
        route = call.group(2)
        if route in methods:
            parts.append({"text": source[position:call.start(2)]})
            parts.append({"managedRoute": route})
            position = call.end(2)
    parts.append({"text": source[position:]})
    return {"name": name, "parts": parts}


def native_recipe(name, source, methods):
    parts = []
    position = 0
    for registration in REGISTRATION.finditer(source):
        route = registration.group(1)
        if route not in methods:
            line_end = source.index("\n", registration.end())
            data = describe_data(route, source[registration.start():line_end])
            if data is not None:
                parts.append({"text": source[position:registration.start()]})
                parts.append({"nativeData": data})
                position = line_end + 1
            continue

        # A registration starts on a four-space line. Lambda bodies and callback
        # adapters end at the next four-space statement or enclosing function.
        following = re.search(r'^    (?![ \t]|\})\S|^\}', source[registration.end():], re.MULTILINE)
        if following is None:
            raise ValueError(f"No end found for {route} in {name}")
        end = registration.end() + following.start()
        parts.append({"text": source[position:registration.start()]})
        parts.append({"nativeMethod": route})
        position = end
    parts.append({"text": source[position:]})
    return {"name": name, "parts": parts}


def export_contract(baseline, abi_path, output):
    abi = json.loads(abi_path.read_text(encoding="utf-8-sig"))
    methods = {method["route"] for method in abi["methods"]}
    sources = {}
    for path in sorted(baseline.glob("AutoRegistry*.cpp")):
        sources[path.name] = path.read_text(encoding="utf-8-sig")
    sink = (baseline / "AutoEventSinks.h").read_text(encoding="utf-8-sig")
    routes = sorted(route for source in sources.values() for route in REGISTRATION.findall(source))
    if not methods <= set(routes) or len(routes) != len(set(routes)):
        raise ValueError("The baseline registry and the legacy method ABI disagree")

    managed = [
        managed_recipe(name, (baseline / name).read_text(encoding="utf-8-sig"), methods)
        for name in ("Bindings.g.cs", "CommonLib.g.cs")
    ]
    native = [native_recipe(name, source, methods) for name, source in sources.items()]
    native.append({"name": "AutoEventSinks.h", "parts": [{"text": sink}]})
    contract = {
        "routes": routes,
        "events": sorted(set(EVENT_BINDING.findall(sink))),
        "managed": managed,
        "native": native,
    }
    data = json.dumps(contract, ensure_ascii=False, separators=(",", ":")).encode("utf-8")
    output.write_bytes(gzip.compress(data, mtime=0))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("baseline", type=Path)
    parser.add_argument("method_abi", type=Path)
    parser.add_argument("output", type=Path)
    options = parser.parse_args()
    export_contract(options.baseline, options.method_abi, options.output)
