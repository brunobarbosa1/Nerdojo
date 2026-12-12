export function emMinutos(segundos: number) {
  const minutos = Math.ceil(segundos / 60);
  return minutos === 1 ? '1 minuto' : `${minutos} minutos`;
}

export function emSegundos(segundos: number) {
  return segundos === 1 ? '1 segundo' : `${segundos} segundos`;
}

export function emRelogio(segundos: number) {
  return `${Math.floor(segundos / 60)}:${String(segundos % 60).padStart(2, '0')}`;
}
