namespace RE {

class Example {
public:
    static Example* Lookup(int id);
    int Overload(int value) const;
    bool Overload(bool value) const;
    virtual bool Evaluate() const;

    template <class T>
    T Identity(T value);

    int Field;

protected:
    void ProtectedMethod();

private:
    void HiddenMethod();
};

template <class T>
struct Box {
    T Read() const;
};

int FreeFunction();
int FreeFunction();

}
