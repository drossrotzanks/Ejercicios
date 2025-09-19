import math

def ejer1():
    Desc = 0.0
    PrecioProducto = float(input("Ingrese el precio del producto: "))
    print("¿Qué tipo de cliente es usted?")
    print("1. Estudiante \n2. Empleado \n3. Cliente Frecuente")
    Codigo = input().upper()

    if Codigo == "ESTUDIANTE":
        Desc = PrecioProducto * 0.1
    elif Codigo == "EMPLEADO":
        Desc = PrecioProducto * 0.15
    elif Codigo == "CLIENTE FRECUENTE":
        Desc = PrecioProducto * 0.2
    else:
        print("Código inválido.")
        return

    Total = PrecioProducto - Desc

    if PrecioProducto > 500:
        DescTotal = Total * 0.05
        TotalDesc = Total - DescTotal
        print("/RESUMEN:")
        print("\nPrecio del producto:", PrecioProducto)
        print("Descuento total:", round(DescTotal + Desc, 1))
        print("Precio final:", round(TotalDesc, 2))
    else:
        print("/RESUMEN:")
        print("\nPrecio del producto:", PrecioProducto)
        print("Descuento total:", Desc)
        print("Precio final:", round(Total, 2))

def ejer2():
    nota = int(input("Ingresar nota (0-20): "))

    match nota:
        case 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10:
            print("Desaprobado")
        case 11 | 12 | 13:
            print("Regular")
        case 14 | 15 | 16 | 17:
            print("Bueno")
        case 18 | 19 | 20:
            print("Excelente")
        case _:
            print("Nota no válida.")
            return

    if nota >= 14 and nota % 2 == 0:
        print("Buen desempeño con nota par.")
        print("Raíz cuadrada:", round(math.sqrt(nota), 1))
        print("Potencia al cubo:", math.pow(nota, 3))
    elif nota % 2 != 0 or nota < 11:
        print("Necesita reforzar.")

    print("Raíz cuadrada:", round(math.sqrt(nota), 1))
    print("Potencia al cubo:", math.pow(nota, 3))
