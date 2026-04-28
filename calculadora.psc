Algoritmo MenuCalculadora
	Escribir " * Programa Calculadora *"
	Escribir  " Menu de Operaciones "
	Escribir " 1. Suma "
	Escribir " 2. Resta " 
	Escribir " 3. Multiplicación "
	Escribir " 4. División "
	Escribir " "
	Escribir " Ingrese el primer numero "
	Leer a
	Escribir " Ingrese el segundo numero "
	Leer b
	Escribir " Ingrese su opcion: "
	Leer opc
	Segun opc Hacer
		1:
			resultado = a + b
		2:
			resultado = a - b
		3: 
			resultado = a * b
		4:
			si b <> 0 Entonces
				resultado = a / b
			SiNo
				Escribir " error no se puede dividir entre 0"
			FinSi
	De Otro Modo:
			Escribir " Opcion no existe "
	FinSegun
	Escribir  "Resultado: ", resultado
FinAlgoritmo
