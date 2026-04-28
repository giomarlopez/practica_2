Algoritmo imc_diagnostico
		Escribir "ingrese su peso (kg): "
		Leer peso
		Escribir  "Ingrese su altura en m: "
		Leer altura
		si peso <= 400 y peso >= 5 Entonces
			si altura <= 2.5 y altura >= 0.6 Entonces 
				imc = peso/(altura ^ 2)
				Escribir  "su IMC es: ", imc
				si imc < 18.5 Entonces
					Escribir "bajo peso"
				SiNo
					si imc >= 18.5 y imc <= 24.9 Entonces
						Escribir "Normal"
					SiNo
						si imc >= 25 y imc <= 29.9 Entonces
							Escribir "Sobre Peso"
						SiNo
							si imc >= 30 Entonces
								Escribir "Obesidad"
							FinSi
						FinSi
					FinSi
				FinSi
			SiNo
				Escribir "Altura Invalida"
			FinSi
		sino	
			Escribir " Peso Invalido"
		FinSi
FinAlgoritmo
	
