<p align="center"><img src="docs/samsung/icon.png" width="128" alt="App icon"></p>
<h1 align="center">Stremio for Samsung TV (Tizen)</h1>
<p align="center"><b>English</b> · <a href="#português">Português</a></p>
<p align="center">
  <a href="https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Windows.zip"><img src="docs/installer/windows-en.svg" alt="Download for Windows" height="64"></a>&nbsp;&nbsp;
  <a href="https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Mac-Apple-Silicon.zip"><img src="docs/installer/mac-en.svg" alt="Download for Mac" height="64"></a>
</p>
<p align="center"><sub>The installer comes with the latest version of the TV app inside.<br><a href="https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Mac-Intel.zip">Mac with an Intel chip</a> · <a href="https://github.com/danillovsky/stremio-tizen/releases/latest/download/Stremio-Tizen.tpk">Only the TV app (.tpk)</a></sub></p>

An unofficial Stremio client for Samsung TVs, with the interface and features of [stremio-tvos](https://github.com/danillovsky/stremio-tvos), the Apple TV version. It is a native app written in C, based on [Origin](https://github.com/betterstremio/origin).

> [!IMPORTANT]
> **Preview: not yet tested on a real Samsung TV.** The package builds and passes its automatic checks, and the screens were checked with arrow keys in a simulator of another platform. Video playback, sound and start-up on a TV still need testing. If you try it, please [open an issue](https://github.com/danillovsky/stremio-tizen/issues) with the TV model, its Tizen version and what happened.

> [!NOTE]
> A non-commercial study project. It is not affiliated with Stremio, Smart Code or Samsung; their names and logos belong to their owners. The app hosts no content: it plays what your own add-ons provide.

## Versions

| Version | Date | What's new | Download |
| --- | --- | --- | --- |
| 1.1 (preview) | Dec 28, 2026 | Installer for Mac and Windows. Fixes aimed at TVs from 2021 on: memory, video window, closing a film; after a crash, a code on the screen | [Windows](https://github.com/danillovsky/stremio-tizen/releases/download/v1.1/Instalador-Stremio-TV-Windows.zip) · [Mac](https://github.com/danillovsky/stremio-tizen/releases/download/v1.1/Instalador-Stremio-TV-Mac-Apple-Silicon.zip) · [Mac Intel](https://github.com/danillovsky/stremio-tizen/releases/download/v1.1/Instalador-Stremio-TV-Mac-Intel.zip) · [TPK](https://github.com/danillovsky/stremio-tizen/releases/download/v1.1/Stremio-Tizen.tpk) |
| 1.0 (preview) | Dec 28, 2026 | First version for Samsung TVs, with the features of the Apple TV version 1.2 | [Download TPK](https://github.com/danillovsky/stremio-tizen/releases/download/v1.0/Stremio-Tizen.tpk) |

## Features

- **Home, Series and Movies** with a large rotating highlight, big posters and a card that opens with trailer, rating and synopsis.
- **Title carousel:** left and right move between titles, OK plays, Down opens the details.
- **Plays straight away:** the app picks the source from your preferences. Dubbed first, or original audio with subtitles if there is no dub, at 1080p and then lower.
- **Automatic source change:** a source that fails or hangs is replaced by the next one.
- **Quality button** in the player: switches up to 4K and carries on from the same moment.
- **Automatic subtitles** in your language when the audio is in another one.
- **Torrent playback**, through the engine included in the package.

## Requirements

- A Samsung TV with **Tizen 4.0 or later** (2018 models onwards). According to the project this port comes from, TVs from 2018 to 2020 have worked best so far.
- A computer or phone on the same network as the TV.
- A free Samsung account, to sign the app for your TV.

## Install

<p align="center"><img src="docs/installer/window-pt.png" width="460" alt="The installer window"></p>

**With the installer** (Mac or Windows): the app is already selected, and the window explains each step.

1. Download the installer for [Mac](https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Mac-Apple-Silicon.zip) ([Intel](https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Mac-Intel.zip)) or [Windows](https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Windows.zip), extract everything and open it.
2. On the TV, open **Apps**, type **12345**, turn **Developer mode** on and enter the number the installer shows. Restart the TV by holding the power button.
3. The installer finds the TV by itself; you can also type its IP. Click **Install**.
4. The first time, sign in to your Samsung account on the page that opens in the browser.

The installer is not signed by Apple or Microsoft, so the system warns the first time. On a Mac, try to open it once, then go to System Settings > Privacy & Security and click **Open Anyway**. On Windows, click **More info** and **Run anyway**.

<details><summary><b>By hand, with Apps2Samsung</b> (also on Linux, Android and iPhone)</summary>

[Apps2Samsung](https://github.com/Apps2Samsung/Apps2Samsung) is the free and open-source tool that signs and installs the app. The installer above uses it inside.

**1. Turn on Developer Mode on the TV**

1. Open Apps2Samsung on the computer or phone you will use. It shows the IP address to enter on the TV, and **Fix Developer Mode** on the TV's card guides you if a step is missing.
2. On the TV, open **Apps** and type **12345** on the remote or the on-screen number pad. On Tizen 10, open **App Settings** inside Apps first.
3. Turn **Developer mode** on, enter that address in **Host PC IP** and confirm.
4. Restart the TV: hold the power button until the logo shows. Standby alone does not count.

**2. Install the app**

1. Download [Stremio-Tizen.tpk](https://github.com/danillovsky/stremio-tizen/releases/latest/download/Stremio-Tizen.tpk).
2. Open Apps2Samsung and select your TV.
3. Choose the downloaded `.tpk` file and press **Install**.
4. The first time, sign in to your Samsung account when asked. The certificate is kept for later installs.
5. Open **Stremio** in the TV's app list and sign in.

You can also add `https://github.com/danillovsky/stremio-tizen` as a source in Apps2Samsung, so the app appears in its list.

</details>

**Updates:** the app tells you when a new version is out. Install the new file over the old one with the same certificate and your settings are kept. Uninstalling erases them.

### If something goes wrong

| Problem | What to try |
| --- | --- |
| The TV does not appear | Check that both are on the same network, that the IP address in Developer mode is right, and restart the TV |
| Certificate or author mismatch | Use the certificate from the first install, or uninstall the app and install again |
| The app shows a start code | Photograph the screen and open an issue with the code |

## Limits

- Sign-in with **Nuvio** does not work in this build: its keys belong to the original project. Signing in with a Stremio account does not depend on them.
- The app recognises a dub by the source's name ("Dublado", "PT-BR", "Dual Áudio"). If an add-on leaves it out, the subtitled version may be chosen.

## Build

GitHub builds the package on every change: see [Actions](https://github.com/danillovsky/stremio-tizen/actions/workflows/tizen.yml). To build it yourself on Linux, see [docs/tizen.md](docs/tizen.md).

## Credits and licence

- [Origin](https://github.com/betterstremio/origin), the app this one is based on ([its README](docs/ORIGIN-README.md)).
- [Stremio Origin for Samsung](https://github.com/stremio-origin/tizen) and [Nuvio Legacy](https://github.com/iqui27/nuvio-native-legacy), the source of the Samsung layer.

Licensed under [GPL-3.0](LICENSE).

---

<a id="português"></a>
<h1 align="center">Stremio para TV Samsung (Tizen)</h1>
<p align="center"><a href="#top">English</a> · <b>Português</b></p>
<p align="center">
  <a href="https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Windows.zip"><img src="docs/installer/windows-pt.svg" alt="Baixar para Windows" height="64"></a>&nbsp;&nbsp;
  <a href="https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Mac-Apple-Silicon.zip"><img src="docs/installer/mac-pt.svg" alt="Baixar para Mac" height="64"></a>
</p>
<p align="center"><sub>O instalador já vem com a última versão do app da TV.<br><a href="https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Mac-Intel.zip">Mac com chip Intel</a> · <a href="https://github.com/danillovsky/stremio-tizen/releases/latest/download/Stremio-Tizen.tpk">Só o app da TV (.tpk)</a></sub></p>

Um cliente não oficial do Stremio para TVs Samsung, com a interface e as funções do [stremio-tvos](https://github.com/danillovsky/stremio-tvos), a versão para Apple TV. É um app nativo escrito em C, baseado no [Origin](https://github.com/betterstremio/origin).

> [!IMPORTANT]
> **Prévia: ainda não testada numa TV Samsung de verdade.** O pacote compila e passa nas verificações automáticas, e as telas foram conferidas com setas num simulador de outra plataforma. Reprodução de vídeo, som e abertura na TV ainda precisam de teste. Se você testar, [abra uma issue](https://github.com/danillovsky/stremio-tizen/issues) com o modelo da TV, a versão do Tizen e o que aconteceu.

> [!NOTE]
> Projeto de estudo, sem fins comerciais. Não é afiliado ao Stremio, à Smart Code nem à Samsung; nomes e logos são de seus donos. O app não hospeda conteúdo: ele toca o que os seus próprios addons oferecem.

## Versões

| Versão | Data | Novidades | Baixar |
| --- | --- | --- | --- |
| 1.1 (prévia) | 28/12/2026 | Instalador para Mac e Windows. Correções voltadas às TVs de 2021 em diante: memória, janela do vídeo, fechar um filme; depois de uma queda, um código na tela | [Windows](https://github.com/danillovsky/stremio-tizen/releases/download/v1.1/Instalador-Stremio-TV-Windows.zip) · [Mac](https://github.com/danillovsky/stremio-tizen/releases/download/v1.1/Instalador-Stremio-TV-Mac-Apple-Silicon.zip) · [Mac Intel](https://github.com/danillovsky/stremio-tizen/releases/download/v1.1/Instalador-Stremio-TV-Mac-Intel.zip) · [TPK](https://github.com/danillovsky/stremio-tizen/releases/download/v1.1/Stremio-Tizen.tpk) |
| 1.0 (prévia) | 28/12/2026 | Primeira versão para TVs Samsung, com as funções da versão 1.2 do Apple TV | [Baixar TPK](https://github.com/danillovsky/stremio-tizen/releases/download/v1.0/Stremio-Tizen.tpk) |

## Funções

- **Início, Séries e Filmes** com destaque grande rotativo, pôsteres grandes e um card que se abre com trailer, nota e sinopse.
- **Carrossel de títulos:** esquerda e direita passam entre os títulos, OK reproduz, para baixo abre os detalhes.
- **Reproduz direto:** o app escolhe a fonte pelas suas preferências. Dublado primeiro, ou áudio original com legenda se não houver dublagem, em 1080p e depois menores.
- **Troca automática de fonte:** uma fonte que falha ou trava é substituída pela próxima.
- **Botão Qualidade** no player: troca até 4K e continua do mesmo ponto.
- **Legenda automática** no seu idioma quando o áudio está em outro.
- **Torrents**, pelo motor incluído no pacote.

## Requisitos

- TV Samsung com **Tizen 4.0 ou mais novo** (modelos a partir de 2018). Segundo o projeto de onde vem este porte, as TVs de 2018 a 2020 são as que funcionaram melhor até agora.
- Um computador ou celular na mesma rede da TV.
- Uma conta Samsung gratuita, para assinar o app para a sua TV.

## Instalação

<p align="center"><img src="docs/installer/window-pt.png" width="460" alt="Janela do instalador"></p>

**Com o instalador** (Mac ou Windows): o app já vem selecionado, e a janela explica cada passo.

1. Baixe o instalador para [Mac](https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Mac-Apple-Silicon.zip) ([Intel](https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Mac-Intel.zip)) ou [Windows](https://github.com/danillovsky/stremio-tizen/releases/latest/download/Instalador-Stremio-TV-Windows.zip), extraia tudo e abra.
2. Na TV, abra **Apps**, digite **12345**, ligue o **Developer mode** e coloque o número que o instalador mostra. Reinicie a TV segurando o botão de ligar.
3. O instalador acha a TV sozinho; você também pode digitar o IP dela. Clique em **Instalar**.
4. Na primeira vez, entre na sua conta Samsung na página que abre no navegador.

O instalador não é assinado pela Apple nem pela Microsoft, então o sistema avisa na primeira vez. No Mac, tente abrir uma vez, depois vá em Ajustes do Sistema > Privacidade e Segurança e clique em **Abrir Mesmo Assim**. No Windows, clique em **Mais informações** e **Executar assim mesmo**.

<details><summary><b>Manualmente, com o Apps2Samsung</b> (também em Linux, Android e iPhone)</summary>

O [Apps2Samsung](https://github.com/Apps2Samsung/Apps2Samsung) é a ferramenta gratuita e de código aberto que assina e instala o app. O instalador acima usa ela por dentro.

**1. Ligue o Modo de desenvolvedor na TV**

1. Abra o Apps2Samsung no computador ou celular que você vai usar. Ele mostra o endereço IP para digitar na TV, e o **Fix Developer Mode**, no cartão da TV, orienta se faltar algum passo.
2. Na TV, abra **Apps** e digite **12345** no controle ou no teclado numérico da tela. No Tizen 10, entre antes em **App Settings**, dentro de Apps.
3. Ligue o **Developer mode**, digite esse endereço em **Host PC IP** e confirme.
4. Reinicie a TV: segure o botão de ligar até aparecer o logo. Só deixar em espera não vale.

**2. Instale o app**

1. Baixe o [Stremio-Tizen.tpk](https://github.com/danillovsky/stremio-tizen/releases/latest/download/Stremio-Tizen.tpk).
2. Abra o Apps2Samsung e selecione a sua TV.
3. Escolha o arquivo `.tpk` baixado e clique em **Install**.
4. Na primeira vez, entre na sua conta Samsung quando ele pedir. O certificado fica guardado para as próximas instalações.
5. Abra o **Stremio** na lista de apps da TV e entre na sua conta.

Você também pode adicionar `https://github.com/danillovsky/stremio-tizen` como fonte no Apps2Samsung, para o app aparecer na lista dele.

</details>

**Atualizações:** o app avisa quando sai uma versão nova. Instale o arquivo novo por cima do antigo, com o mesmo certificado, e as suas configurações continuam. Desinstalar apaga tudo.

### Se algo der errado

| Problema | O que tentar |
| --- | --- |
| A TV não aparece | Confira se os dois estão na mesma rede e se o IP do Developer mode está certo, e reinicie a TV |
| Erro de certificado ou de autor | Use o certificado da primeira instalação, ou desinstale o app e instale de novo |
| O app mostra um código de início | Fotografe a tela e abra uma issue com o código |

## Limitações

- O login no **Nuvio** não funciona neste build: as chaves são do projeto original. O login com conta Stremio não depende delas.
- O app reconhece a dublagem pelo nome da fonte ("Dublado", "PT-BR", "Dual Áudio"). Se o addon não informar, ele pode escolher a versão legendada.

## Compilar

O GitHub compila o pacote a cada mudança: veja em [Actions](https://github.com/danillovsky/stremio-tizen/actions/workflows/tizen.yml). Para compilar no Linux, veja [docs/tizen.md](docs/tizen.md).

## Créditos e licença

- [Origin](https://github.com/betterstremio/origin), o app em que este se baseia ([README dele](docs/ORIGIN-README.md)).
- [Stremio Origin para Samsung](https://github.com/stremio-origin/tizen) e [Nuvio Legacy](https://github.com/iqui27/nuvio-native-legacy), de onde vem a camada da Samsung.

Licença [GPL-3.0](LICENSE).
