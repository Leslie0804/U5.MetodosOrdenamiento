# Unidad 5. Métodos de ordenamiento

**Estructura de Datos** · Leslie Sofia Perez Romo · Matrícula I25050555 · Grupo III Informática

Repositorio de la **Tarea 5.2: práctica de programación y banco de pruebas de algoritmos de ordenamiento**.
También contiene, en `docs/`, el documento de la **Tarea 5.1: cuadro comparativo de algoritmos de ordenamiento interno y externo**.

- Video de la tarea 5.1: [enlace de YouTube pendiente]
- Video de la tarea 5.2: [enlace de YouTube pendiente]

## Descripción

Programa en C# (.NET 10) con **ocho algoritmos de ordenamiento** escritos desde cero:

| Tipo | Algoritmo | Variante implementada |
|------|-----------|-----------------------|
| Interno | Burbuja | Con bandera de corte: se detiene si una pasada no hace intercambios |
| Interno | Quicksort (pivote último) | Partición de Lomuto con el último elemento como pivote (versión clásica) |
| Interno | Quicksort (mediana de 3) | El pivote es la mediana entre el primero, el central y el último |
| Interno | ShellSort | Secuencia de saltos de Knuth: 1, 4, 13, 40, 121… |
| Interno | Radix LSD | Base 10, del dígito menos significativo al más significativo; acepta negativos |
| Externo | Intercalación | Corridas iniciales de 4 096 registros ordenadas en memoria e intercaladas por pares |
| Externo | Mezcla Directa | Corridas de longitud 1, 2, 4, 8… con archivos auxiliares F1 y F2 |
| Externo | Mezcla Natural | Aprovecha las corridas que ya vienen ordenadas en los datos |

Incluye un **banco de pruebas**. Genera datos aleatorios con una semilla fija (25050555) y mide el **tiempo de CPU** y el tiempo real de cada algoritmo con 10 000, 50 000 y 100 000 registros. Prueba tres condiciones: orden aleatorio, datos ya ordenados y orden inverso. Además, compara cada resultado contra una ordenación de referencia y exporta todo a CSV.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Visual Studio 2026 con la carga de trabajo "Desarrollo de escritorio de .NET" (opcional, si se usa la terminal).
- Conexión a internet la primera vez, para que NuGet descargue xUnit (solo lo usa el proyecto de pruebas).

## Cómo ejecutar

### En Visual Studio 2026

1. Abre `MetodosOrdenamiento.sln`.
2. En el Explorador de soluciones, haz clic derecho en **Ordenamiento.Consola** y elige **Establecer como proyecto de inicio**.
3. Para medir tiempos, cambia la configuración de **Debug** a **Release** en la barra superior.
4. Presiona **Ctrl + F5** para iniciar sin depurar.
5. Para las pruebas, abre **Prueba > Explorador de pruebas** y elige **Ejecutar todas las pruebas**. Cada prueba aparece con su ID (CP-01…CP-59).

### Por terminal

```bash
# Compilar toda la solución (debe terminar con 0 advertencias y 0 errores)
dotnet build MetodosOrdenamiento.sln -c Release

# Menú interactivo
dotnet run --project src/Ordenamiento.Consola -c Release

# Banco de pruebas completo sin menú, con exportación a CSV
dotnet run --project src/Ordenamiento.Consola -c Release -- --banco completo --csv resultados.csv

# Versión rápida del banco (1 000, 5 000 y 10 000 datos)
dotnet run --project src/Ordenamiento.Consola -c Release -- --banco rapido

# Demostración automática de casos límite
dotnet run --project src/Ordenamiento.Consola -c Release -- --demo

# Pruebas unitarias
dotnet test
```

### Menú de la consola

```
==============================================================
 Unidad 5. Métodos de ordenamiento (Estructura de Datos)
 Leslie Sofia Perez Romo  |  I25050555  |  III Informática
==============================================================
 1. Ordenar una lista que tú escribes
 2. Ver la traza paso a paso de un algoritmo
 3. Intercalar dos archivos ordenados
 4. Banco de pruebas rápido (1 000, 5 000 y 10 000 datos)
 5. Banco de pruebas completo (10 000, 50 000 y 100 000 datos)
 6. Demostración automática de casos límite
 0. Salir
==============================================================
```

Toda la entrada se valida con `TryParse`, así que un dato mal escrito nunca cierra el programa. Los mensajes llevan los prefijos `[OK]`, `[ERROR]` y `[AVISO]`, sin colores ni emojis. En la traza, Intercalación usa bloques de 4 registros para que se vean las intercalaciones con pocos datos; el banco usa bloques de 4 096.

## Estructura del repositorio

```
Unidad5-MetodosOrdenamiento/
├── MetodosOrdenamiento.sln
├── src/
│   ├── Ordenamiento.Core/              Biblioteca de clases (no usa Console)
│   │   ├── Comun/                      Conteo de operaciones y validaciones
│   │   ├── Internos/                   Burbuja, Quicksort, ShellSort, Radix
│   │   ├── Externos/                   Intercalación, Mezcla Directa, Mezcla Natural
│   │   ├── Datos/                      Generador de datos y condiciones
│   │   ├── Banco/                      Medidor de tiempo, banco de pruebas, CSV
│   │   └── CatalogoDeAlgoritmos.cs
│   └── Ordenamiento.Consola/           Aplicación de consola con menú
│       ├── Interfaz/                   Entrada validada, mensajes, vista de arreglos
│       ├── Algoritmos/                 Adaptadores con traza paso a paso
│       └── Opciones/                   Una clase por opción del menú
├── tests/
│   └── Ordenamiento.Tests/             59 pruebas xUnit (CP-01 a CP-59)
├── herramientas/                       Scripts de gráficas, diagramas y pruebas funcionales
└── docs/
    ├── Tarea5.1_CuadroComparativo_Ordenamiento.pdf
    ├── Tarea5.2_Reporte_BancoDePruebas.pdf
    └── resultados/                     CSV y salida del banco completo
```

## Complejidad

| Algoritmo | Mejor caso | Caso promedio | Peor caso | Espacio adicional | Estable |
|-----------|-----------|---------------|-----------|-------------------|---------|
| Burbuja (con bandera) | O(n) | O(n²) | O(n²) | O(1) | Sí |
| Quicksort (pivote último) | O(n log n) | O(n log n) | O(n²) con datos ordenados o inversos | O(log n) pila | No |
| Quicksort (mediana de 3) | O(n log n) | O(n log n) | O(n²) (raro; por ejemplo, muchos repetidos) | O(log n) pila | No |
| ShellSort (Knuth) | O(n log n) | ≈ O(n^1.25) empírico | O(n^1.5) | O(1) | No |
| Radix LSD (base 10) | O(d·(n + b)) | O(d·(n + b)) | O(d·(n + b)) | O(n + b) | Sí |
| Intercalación (bloques de M) | O(n log n) | O(n log n) | O(n log n) | O(M) memoria + O(n) disco | Sí* |
| Mezcla Directa | O(n log n) | O(n log n) | O(n log n) | O(1) memoria + O(n) disco | Sí |
| Mezcla Natural | O(n) si ya está ordenado | O(n log n) | O(n log n) | O(1) memoria + O(n) disco | No garantizada |

En Radix, d es el número de dígitos de la clave mayor y b = 10. En Intercalación (\*), la estabilidad depende del método con que se ordenan los bloques; aquí es Radix, que es estable.

## Diagramas

### Partición de Lomuto (Quicksort)

```
 inicio                                      fin
   |                                          |
 [ menores que p | mayores o iguales | sin revisar | p ]
                 ^                    ^
        fronteraDeMenores          actual

 Si datos[actual] < p: se intercambia con datos[fronteraDeMenores]
 y la frontera avanza. Al final, p se coloca en la frontera.
```

### Mezcla Directa: una pasada con corridas de longitud 2

```
 F  : [3 5][1 8][2 9][7]          corridas de 2
        |    |    |   |
        v    v    v   v           partir alternando
 F1 : [3 5]     [2 9]
 F2 :      [1 8]     [7]
        \     /    \   /
         v   v      v v           fusionar por pares
 F  : [1 3 5 8]    [2 7 9]        corridas de 4
```

### Radix LSD: una distribución estable por dígito

```
 Entrada:          170  45  75  90  802  24  2  66
 Por unidades:     170  90 802   2   24  45 75  66
 Por decenas:      802   2  24  45   66 170 75  90
 Por centenas:       2  24  45  66   75  90 170 802
```

## Resultados del banco (CPU, ms, 100 000 registros)

| Algoritmo | Aleatorio | Ordenado | Inverso |
|-----------|----------:|---------:|--------:|
| Burbuja | 15 775.58 | 0.14 | 7 685.21 |
| Quicksort (pivote último) | 6.67 | 2 535.47 | 2 557.12 |
| Quicksort (mediana de 3) | 7.07 | 1.94 | 4.04 |
| ShellSort | 10.36 | 0.94 | 2.12 |
| Radix LSD | 3.82 | 3.86 | 3.87 |
| Intercalación | 47.42 | 40.79 | 40.10 |
| Mezcla Directa | 128.06 | 119.59 | 116.66 |
| Mezcla Natural | 125.05 | 3.73 | 127.80 |

Las mediciones se tomaron en un Intel Xeon a 2.30 GHz con Ubuntu 24.04 y .NET 10.0.16, compilando en Release. En otra computadora los tiempos cambian, pero las proporciones entre algoritmos se mantienen. El CSV completo y la salida de la consola están en `docs/resultados/`.

## Pruebas

- **59 pruebas unitarias xUnit (130 casos al expandir las teorías)**. Cubren casos normales, casos límite (arreglo vacío, un elemento, repetidos, extremos de `int`) y errores. También verifican las propiedades de complejidad con el número exacto de comparaciones, por ejemplo n(n-1)/2 para el peor caso de Burbuja.
- **18 pruebas funcionales de la consola (CF-01 a CF-18)**. Están en `herramientas/pruebas_funcionales.sh`.

## Decisiones de diseño (Clean Code)

- **Patrón Método Plantilla**. `OrdenamientoInterno<T>` y `OrdenamientoExterno` validan la entrada y cuentan las operaciones; cada algoritmo solo implementa su estrategia.
- **Patrón Adaptador**. `IAlgoritmoMedible` permite medir de la misma forma un arreglo en memoria y un archivo en disco.
- **Patrón Observador**. Los algoritmos informan cada paso sin depender de la consola. El texto del paso solo se construye si hay un observador, así que la traza no agrega tiempo a las mediciones.
- **Nombres en español**, sin números mágicos (todo es una constante con nombre) y con métodos cortos de una sola responsabilidad.
- **Mensajes de error en español**, mediante la clase `Validar`.
