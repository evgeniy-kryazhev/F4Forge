#pragma once

#include "serialization.h"
#include <RE/S/Setting.h>

namespace f4forge::game_data
{
DataValue ReadSettingValue(const RE::Setting& setting);
void WriteSettingValue(RE::Setting& setting, const DataValue& value);
float ReadFiniteSettingFloat(const DataValue& value);
}
