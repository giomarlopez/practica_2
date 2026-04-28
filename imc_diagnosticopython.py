
import math
from unittest import case
peso = float(input(" Ingrese su peso en (kg) : "))
altura = float(input("Ingrese su altura en (m) : "))

imc = peso / math.pow(altura, 2)

print("Su IMC es:", imc)

if (imc < 18.5):
    opc = 1
elif (imc >= 18.25 and imc <= 24.9):
    opc = 2
elif (imc >= 25 and imc <= 29.9):
    opc = 3
else: 
    imc >= 29.9
    opc = 4

match opc:
    case 1:
        print("Bajo peso")
    case 2:
        print("Peso normal")
    case 3:
        print("Sobrepeso")
    case 4:
        print("Obesidad")
