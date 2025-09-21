
import math
from tkinter import ROUND


def ejer1():

    print("Bienvenido")
    produc_prec = float(input("Ingrese el precio del producto: "))
    codigo_desc = int(input("\nIngrese el codigo de descuento"
                            "\n1. Estudiante"
                            "\n2. Empleado"
                            "\n3. Cliente frecuente"
                            "\nOpcion seleccionada: "
                            ))

    match (codigo_desc):

        case 1:
            
            print("\nObtuvo un descuento del 10%")
            desc_codigo = 0.10

        case 2:

            print("\nObtuvo un descuento del 15%")
            desc_codigo = 0.15

        case 3:

            print("\nObtuvo un descuento del 20%")
            desc_codigo = 0.20

        case _:

            desc_codigo = 0
            print("\nOpcion incorrecta")
            return

    if(produc_prec > 500):

        print("Ademas, obtendra un 5% de descuento adicional por compras mayores a S/.500")
        desc_producto = 0.05

    else:

        desc_producto = 0

    desc_final = produc_prec * (desc_codigo + desc_producto)
    produc_prec_final = round((produc_prec - desc_final), 2)

    print(f"\nEl precio final es: S/.{produc_prec_final}")



def ejer2():

    print("\nBienvenido")
    nota = int(input("Ingrese su nota (0-20): "))
    
    if(nota >= 0 and nota <= 20):

        match (nota):

            case 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10:

                print("\nDesaprobado")

            case 11 | 12 | 13:

                print("\nRegular")

            case 14 | 15 | 16 | 17:

                print("\nBueno")

            case 18 | 19 | 20:

                print("\nExcelente")
    
    else:
        print("Error, ingrese nuevamente")
        return

    if (nota >= 14 and nota % 2 == 0):

        print("\nBuen desempeno con nota par")

    if (nota < 11 or nota % 2 != 0):

        print("\nNecesita reforzar")

    raiz_cuad = round(math.sqrt(nota),1)
    pot_cubo = nota ** 3

    print(f"\nLa raiz cuadrada de la nota es: {raiz_cuad}")
    print(f"La potencia al cubo de la nota es: {pot_cubo}")
    



ejer2()