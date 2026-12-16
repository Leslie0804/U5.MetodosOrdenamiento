#!/usr/bin/env bash
# Ejecuta la consola con entradas preparadas y verifica que la salida contenga el texto esperado.
# Uso: pruebas_funcionales.sh <ruta a Ordenamiento.Consola.dll> <carpeta de evidencias>
DLL="$1"
EVIDENCIAS="$2"
mkdir -p "$EVIDENCIAS"
PASARON=0
FALLARON=0

caso() {
  local id="$1" entrada="$2" esperado="$3" codigo_esperado="$4"; shift 4
  local salida="$EVIDENCIAS/$id.txt"
  printf "%b" "$entrada" | dotnet "$DLL" "$@" > "$salida" 2>&1
  local codigo=$?
  if grep -qF -- "$esperado" "$salida" && [ "$codigo" = "$codigo_esperado" ]; then
    echo "PASA  $id (código $codigo)"; PASARON=$((PASARON+1))
  else
    echo "FALLA $id (código $codigo, se buscaba: $esperado)"; FALLARON=$((FALLARON+1))
  fi
}

caso CF-01 "abc\n0\n" '[ERROR] "abc" no es válido. Escribe un número entero entre 0 y 6.' 0
caso CF-02 "9\n-1\n0\n" '[ERROR] "9" no es válido. Escribe un número entero entre 0 y 6.' 0
caso CF-03 "\n0\n" '[ERROR] "" no es válido. Escribe un número entero entre 0 y 6.' 0
caso CF-04 "1\n3\n5 x 3\n5 2 9 1\n\n0\n" '[ERROR] "x" no es un entero válido' 0
caso CF-05 "1\n1\n99999999999 4\n4 2\n\n0\n" '[ERROR] "99999999999" no es un entero válido' 0
caso CF-06 "1\n3\n40 7 -2 15 0 7\n\n0\n" '[OK] Lista ordenada.' 0
caso CF-07 "2\n7\n2\n25\n8\n3\n\n0\n" '[ERROR] "25" no es válido. Escribe un número entero entre 2 y 20.' 0
caso CF-08 "2\n8\n1\n5 3 8 1 9 2 7\n\n0\n" 'Pasada 2: 2 corridas naturales de F repartidas en F1 y F2' 0
caso CF-09 "3\n1 4 9\n2 4 10\n\n0\n" '[OK] Intercalación terminada.' 0
caso CF-10 "3\n1 9 3\n2 4\n\n0\n" '[ERROR] El archivo '"'"'A.bin'"'"' no está ordenado: después de 9 aparece 3.' 0
caso CF-11 "4\nquizá\nn\n\n0\n" '[ERROR] Responde con s (sí) o n (no).' 0
caso CF-12 "4\ns\ns\n$EVIDENCIAS/cf12-banco-rapido.csv\n\n0\n" '[OK] 72 de 72 mediciones produjeron una salida correcta.' 0
caso CF-13 "6\n\n0\n" '[OK] Verificaciones correctas: 78 de 78.' 0
caso CF-14 "1\n2\n" '[AVISO] La entrada se cerró; el programa termina.' 0
caso CF-15 "" 'Uso:' 1 --xyz
caso CF-16 "" 'Tipo de banco desconocido: "lento".' 1 --banco lento
caso CF-17 "0\n" 'Programa terminado. Hasta luego.' 0
caso CF-18 "1\n1\n\n\n0\n" '(arreglo vacío: 0 elementos)' 0

echo "Pruebas funcionales: $PASARON pasaron, $FALLARON fallaron."
