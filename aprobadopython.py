nota = float(input("Ingrese la nota: "))
if nota <= 20 and nota >= 0:
    if nota >= 20:
        print("Exelente")
    elif nota >= 11:
        print("Aprobado")
    else:
        print("Desaprobado")
else:
    print("Nota no valida")