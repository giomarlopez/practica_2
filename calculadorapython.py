print ("*** MENU CALCULADORA ***")
print (" Menu Operaciones ")
print(" 1. Suma ")
print(" 2. Resta ")
print(" 3. Multiplicacion ")
print(" 4. Division ")
print(" ")
resultado = 0.0
a = float(input( "Ingresa el primer numero: "))
b = float(input( "Ingresa el segundo numero: "))
opc = float(input( "Ingresa la opcion: "))
match opc:
    case 1:
        resultado = a + b
    case 2:
        resultado = a - b
    case 3:
        resultado = a * b
    case 4:
        if b != 0:
            resultado = a/b
        else:
            print("No se puede dividir por cero")
print(" Resultado: ", resultado)

