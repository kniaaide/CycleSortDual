# Cycle Sort · C# (.NET 8) en Windows Forms y en consola

Programa en C# que ordena números con el algoritmo **Cycle Sort** (ordenamiento por ciclos) y se puede usar de dos formas con el mismo código de ordenamiento:

- **Modo ventana** (Windows Forms): interfaz gráfica con entrada de datos, métricas y registro paso a paso.
- **Modo consola**: menú interactivo o ejecución directa desde el símbolo del sistema.

> Cycle Sort fue descrito por Bruce K. Haddon en 1990. Su principal característica es que **minimiza las escrituras** en el arreglo: cada valor se escribe 0 veces (si ya está en su lugar) o 1 sola vez en su posición final.

---

## Características

- Algoritmo Cycle Sort comentado, en orden **ascendente** o **descendente**.
- Manejo de **valores repetidos**.
- Métricas de cada ejecución: **escrituras, comparaciones y ciclos**.
- **Registro paso a paso** de cada ciclo y de cada escritura.
- Entrada manual, **números aleatorios** y **casos de prueba** predefinidos.
- Validación de datos: entrada vacía, texto no numérico o más de 1000 elementos muestran un aviso y el programa no se cierra.

## Complejidad

| Concepto | Valor |
|---|---|
| Tiempo (mejor, promedio y peor caso) | O(n²) |
| Espacio auxiliar | O(1) |
| Escrituras en el arreglo | ≤ n |
| In situ | Sí |
| Estable | No |

---

## Requisitos

- Windows 10 u 11.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- Opcional: Visual Studio 2022 (17.8 o superior) con la carga de trabajo **Desarrollo de escritorio de .NET**.

## Estructura del proyecto

```
CycleSortDual/
├── CycleSortDual.sln         Solución de Visual Studio
├── CycleSortDual.csproj      Proyecto (net8.0-windows, Windows Forms)
├── Program.cs                Punto de entrada: elige ventana o consola
├── CycleSortAlgorithm.cs     Algoritmo Cycle Sort y clase de resultados
├── ConsoleRunner.cs          Modo consola (menú y argumentos)
├── TestData.cs               Casos de prueba compartidos
├── MainForm.cs               Lógica de la ventana
└── MainForm.Designer.cs      Controles de la ventana
```

La lógica de ordenamiento está solo en `CycleSortAlgorithm.cs`; la ventana y la consola únicamente le pasan los datos y muestran el resultado.

---

## Cómo compilar y ejecutar

### Con Visual Studio

1. Abre `CycleSortDual.sln`.
2. Compila con **Ctrl + Shift + B** y ejecuta con **F5** (abre la ventana).

### Desde el símbolo del sistema

Entra a la carpeta del proyecto con `cd` y usa:

```bat
dotnet run
```

Para compilar y obtener el `.exe`:

```bat
dotnet build
bin\Debug\net8.0-windows\CycleSortDual.exe --consola
```

---

## Uso en modo consola

El modo consola se activa con `--consola` (también `-c` o `/c`). Si usas `dotnet run`, escribe `--` antes de las opciones para que se las pase al programa.

| Qué quieres | Comando |
|---|---|
| Abrir la ventana | `dotnet run` |
| Menú interactivo | `dotnet run -- --consola` |
| Ordenar directo (ascendente) | `dotnet run -- --consola 5,3,1,4,2` |
| Ordenar directo (descendente) | `dotnet run -- --consola 5,3,1,4,2 --desc` |
| Ayuda | `dotnet run -- --ayuda --consola` |

Opciones: `--desc` o `-d` (descendente), `--asc` o `-a` (ascendente, por defecto), `--ayuda`, `-h` o `/?`.

Los números se pueden separar con comas, punto y coma o espacios. Si hay un dato inválido, el programa muestra el error y termina con código 1.

### Menú interactivo

```
  1) Escribir mis propios números
  2) Generar números aleatorios
  3) Usar un caso de prueba
  0) Salir
```

Después de elegir los datos, el programa pregunta el orden (`A` ascendente o `D` descendente; Enter = ascendente).

### Ejemplo de salida

`dotnet run -- --consola 5,3,1,4,2`

```
--- Paso a paso ---
Orden ascendente | n = 5 | arreglo: [5, 3, 1, 4, 2]
CICLO 1 (inicio en posición 0), valor en mano: 5
  Escritura 1: 5 → posición 4 (sale 2)
  Escritura 2: 2 → posición 1 (sale 3)
  Escritura 3: 3 → posición 2 (sale 1)
  Escritura 4: 1 → posición 0 (sale 5)
  Ciclo 1 cerrado. Arreglo: [1, 2, 3, 4, 5]
Posición 1: el valor 2 ya está en su lugar (sin escrituras).
Posición 2: el valor 3 ya está en su lugar (sin escrituras).
Posición 3: el valor 4 ya está en su lugar (sin escrituras).
Total: 4 escrituras, 22 comparaciones, 1 ciclos.

--- Resultado ---
Arreglo original: [5, 3, 1, 4, 2]
Arreglo ordenado: [1, 2, 3, 4, 5]
Escrituras: 4 | Comparaciones: 22 | Ciclos: 1
```

> Si la flecha `→` no se ve bien en tu consola, usa Windows Terminal o ejecuta `chcp 65001` antes del programa.

---

## Uso en modo ventana

1. Escribe los números separados por comas (o usa **Generar aleatorios** o **Cargar caso**).
2. Elige **Ascendente** o **Descendente**.
3. Pulsa **Ordenar** (o la tecla Enter).
4. Revisa el arreglo original y el ordenado, las métricas y el registro paso a paso.

| Control | Función |
|---|---|
| Datos de entrada | Enteros separados por comas o punto y coma |
| Cantidad + Generar aleatorios | Crea de 1 a 200 valores entre 1 y 99 |
| Caso de prueba + Cargar caso | Carga un caso predefinido en la entrada |
| Ascendente / Descendente | Orden de salida |
| Ordenar | Ejecuta Cycle Sort |
| Limpiar | Borra entrada, resultados y registro |

---

## Casos de prueba

| Caso | Entrada | Orden | Salida | Escrituras | Comparaciones | Ciclos |
|---|---|---|---|---|---|---|
| Desordenado | `[5, 3, 1, 4, 2]` | Ascendente | `[1, 2, 3, 4, 5]` | 4 | 22 | 1 |
| Con repetidos | `[4, 2, 4, 1, 2]` | Ascendente | `[1, 2, 2, 4, 4]` | 4 | 16 | 2 |
| Descendente | `[7, 2, 9, 4, 6]` | Descendente | `[9, 7, 6, 4, 2]` | 4 | 22 | 1 |
| Ya ordenado | `[1, 2, 3, 4, 5]` | Ascendente | `[1, 2, 3, 4, 5]` | 0 | 10 | 0 |

El caso «Ya ordenado» muestra que Cycle Sort no escribe nada cuando todo está en su lugar, pero igual compara: por eso su mejor caso sigue siendo O(n²) en tiempo.

---

## Notas técnicas

- El proyecto usa `OutputType` **Exe** (subsistema de consola) para poder imprimir en la consola de Windows. En modo ventana, `Program.cs` llama a `FreeConsole()` para ocultar la consola vacía.
- `CycleSortAlgorithm.Sort` trabaja sobre una copia del arreglo, así que la entrada original no se modifica.

## Autora

Kenia Aide Martínez Vallesteros · Ingeniería en Informática · Instituto Tecnológico Superior de Monclova (TECNM).

## Fuentes de información

- Cycle Sort. (2019, February 3). Retrieved November 25, 2019, from https://www.geeksforgeeks.org/cycle-sort/.
- (Cycle Sort.). Retrieved November 25, 2019, from https://www.tutorialspoint.com/Cycle-Sort.
- Cycle Sort. (n.d.). Retrieved November 25, 2019, from https://www.youtube.com/watch?v=ZSJGf5Ngw18.
- The Sound of Sorting - "Audibilization" and Visualization of Sorting Algorithms. (n.d.). Retrieved November 25, 2019, from http://panthema.net/2013/sound-of-sorting/.
- Referencia complementaria: Haddon, B. K. (1990). Cycle-sort: A linear sorting method. The Computer Journal, 33(4), 365–367.
