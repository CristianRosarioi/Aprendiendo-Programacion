# Sigue los datos desde el mensaje «retorna | length -> msj.length()» hasta «msj.erase(2, 1);».
def main():
    una = "Lo unico que no cambia es el cambio."
    msj = "Vive como si fueras a morir manana, "
    msj += "aprende como si fueras a vivir para siempre."

    print(f"retorna | length -> msj.length(): {len(msj)}")
    print(f"retorna | empty  -> msj.empty() : {int(len(msj) == 0)}")
    print(f"retorna | at     -> msj.at(int) : {msj[7]}")
    print(f"retorna | substr -> msj.substr(2, 4): {msj[2:2 + 4]}")
    print(f"retorna | substr -> msj.substr(70): {msj[70:]}")
    print(f"retorna | size   -> msj.size()    : {len(msj)}")
    print(f"retorna | data   -> msj.data()    : {msj}")
    print(f"retorna | c_str  -> msj.c_str()   : {msj}")
    print(f"retorna | find   -> msj.find(char, int): {msj.find('z')}")
    print("msj.push_back('Z'); \n", end="", flush=True)

    msj += 'Z'

    print(f"{msj}")
    print("msj.insert(2, '@'); \n", end="", flush=True)

    msj = msj[:2] + "@**@" + msj[2:]

    print(f"{msj}")
    print("msj.erase(2, 1); \n", end="", flush=True)

    msj = msj[:2] + msj[2 + 1:]

    print(f"{msj}")

    msj, una = una, msj
    msj, una = una, msj

    print(f"{msj}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
