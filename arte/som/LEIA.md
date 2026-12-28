# Som
**Ouça primeiro:** `previa-dos-sons.mp4`, 2 minutos, com o nome de cada som na tela. Na prévia, a música sozinha está mais alta do que no jogo; o trecho "Tudo junto" usa os volumes do jogo.

Tudo é calculado (onda e ruído) ou tocado pelos sintetizadores do SoundCraft. Nenhuma gravação, amostra ou melodia de terceiros.

| Arquivo | O que é |
|---|---|
| `para-unity/` | Os OGG do jogo, 48 kHz. Efeitos em mono; músicas e feriado em estéreo |
| `sons.json` | Nome, uso, grupo de volume, volume sugerido, laço e variações |
| `medidas.txt` | Duração, pico, volume e emenda de cada arquivo |
| `sessoes/` | Abrem no SoundCraft. `menu`, `partida-musica` e `fim` têm todas as notas; as outras têm cada efeito já pronto, com marcador de nome. Os WAV que elas usam não vão para o GitHub: em outra máquina, rode o `refaz.sh` antes de abrir |
| `efeitos.py`, `musica.py` | Onde se muda um som ou uma nota |
| `refaz.sh` | Refaz e confere tudo, em 3 minutos. **Apaga e recria `para-unity/` e `sessoes/`**: se editar uma sessão à mão, salve com outro nome fora dali |

## Na Unity
- **Música da partida:** as três camadas têm exatamente o mesmo tamanho (76,8 s). Comece as três juntas com `PlayScheduled` e mexa só no volume: a 1 sempre; a 2 entra de 30% a 60% de travamento; a 3, de 60% a 85%. Suba e desça em 2 s.
- **Laços:** `loop` ligado e importação em Vorbis ou PCM, nunca MP3. Na Unity a emenda ainda precisa ser testada.
- **Variações:** sorteie sem repetir a última. Tecla e figurinha podem variar o tom em 3%.
- **Pausa** para tudo. **Atualização do sistema** para fogo, alarme e puxão, e a música cai pela metade.
- **Feriado:** a música some em 3 s e fica só `feriado_ambiente`.
- Os volumes e as faixas de travamento são ponto de partida, para acertar de ouvido.
