(function () {
  var escolhido;
  try {
    escolhido = localStorage.getItem('theme');
  } catch {
    escolhido = null;
  }
  var sistemaEscuro = matchMedia('(prefers-color-scheme: dark)').matches;
  var escuro = escolhido === 'dark' || (escolhido !== 'light' && sistemaEscuro);
  document.documentElement.classList.toggle('dark', escuro);
})();
