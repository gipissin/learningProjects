let listaDeNumerosSorteados = [];
let numeroLimite = 100;
let numeroSecreto = gerarNumeroAleatorio();
console.log(numeroSecreto);
let tentativas = 1;

function exibirTextoNaTela(tag , texto) {
    let campo = document.querySelector(tag);
    campo.innerHTML = texto;
    responsiveVoice.speak(texto, 'Brazilian Portuguese Female', {rate:1.2}); // funcionalidade no html <script src="https://code.responsivevoice.org/responsivevoice.js"></script>
}

function exibirMensagemInicial() {
    exibirTextoNaTela('h1', 'Jogo do número secreto');
    exibirTextoNaTela('p', 'Escolha um número entre 1 e 100');
}

exibirMensagemInicial();

function verificarChute() {
    let chute = document.querySelector('input').value;
    if(chute == numeroSecreto) {
     exibirTextoNaTela('h1', 'Você acertou!');  
     let palavraTentativa = tentativas == 1? 'tentativa' : 'tentativas'; 
     let mensagemTentativas = `Você descobriu o número secreto com ${tentativas} ${palavraTentativa}!`;
     exibirTextoNaTela('p', mensagemTentativas); 
     document.getElementById('reiniciar').removeAttribute('disabled'); // para habilitar o botão de reiniciar
    } else {
        if(chute < numeroSecreto) {
            exibirTextoNaTela('h1', 'Você errou!');
            exibirTextoNaTela('p', 'O número secreto é maior que ' + chute);
        }
        else {
            exibirTextoNaTela('h1', 'Você errou!');
            exibirTextoNaTela('p', 'O número secreto é menor que ' + chute);
        }
    tentativas++;
    limparCampo();
    }
}

function gerarNumeroAleatorio() {
    let numeroEscolhido = parseInt(Math.random() * numeroLimite + 1);
    let quantidadeDeElementosNaLista = listaDeNumerosSorteados.length //é a quantidade total da lista
    
    if (quantidadeDeElementosNaLista == numeroLimite) { //se a quantidade total de elementos na lista for igual 10
        listaDeNumerosSorteados = [];  //podemos iniciar novamente a lista
    }

    if (listaDeNumerosSorteados.includes(numeroEscolhido)) {
        return gerarNumeroAleatorio();
    } else {
        listaDeNumerosSorteados.push(numeroEscolhido);
        return numeroEscolhido;
    }
}

function limparCampo() {
    let chute = document.querySelector('input');	
    chute.value = '';
}

function reiniciarJogo() {
    numeroSecreto = gerarNumeroAleatorio();
    limparCampo();
    tentativas = 1;  
    exibirMensagemInicial();
    document.getElementById('reiniciar').setAttribute('disabled', 'true'); // para desabilitar o botão de reiniciar
}


