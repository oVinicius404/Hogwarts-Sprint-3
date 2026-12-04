const API_URL = '/api';

document.addEventListener('DOMContentLoaded', () => {
    const token = localStorage.getItem('jwt_hogwarts');
    if (token) {
        mostrarPainel();
        carregarProfessores();
    }
});

function mostrarAlerta(mensagem, tipo = 'success') {
    const alerta = document.getElementById('alerta');
    alerta.className = `alerta alerta-${tipo}`;
    alerta.textContent = mensagem;
    alerta.classList.remove('oculto');

    setTimeout(() => alerta.classList.add('oculto'), 4000);
}

async function registrarUsuario() {
    const nomeDeUsuario = document.getElementById('authUsuario').value.trim();
    const senha = document.getElementById('authSenha').value.trim();

    if (!nomeDeUsuario || !senha) {
        mostrarAlerta('Preencha usuário e senha para registrar.', 'warning');
        return;
    }

    const resposta = await fetch(`${API_URL}/auth/registrar`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ nomeDeUsuario, senha })
    });

    const dados = await resposta.json();
    if (resposta.ok) {
        mostrarAlerta(dados.mensagem || 'Usuário criado! Agora clique em Entrar.', 'success');
    } else {
        mostrarAlerta(dados.mensagem || 'Erro ao registrar usuário.', 'danger');
    }
}

document.getElementById('formAuth').addEventListener('submit', async (e) => {
    e.preventDefault();

    const nomeDeUsuario = document.getElementById('authUsuario').value.trim();
    const senha = document.getElementById('authSenha').value.trim();

    const resposta = await fetch(`${API_URL}/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ nomeDeUsuario, senha })
    });

    const dados = await resposta.json();
    if (resposta.ok && dados.token) {
        localStorage.setItem('jwt_hogwarts', dados.token);
        mostrarAlerta(`Bem-vindo a Hogwarts, ${dados.usuario}!`, 'success');
        mostrarPainel();
        carregarProfessores();
    } else {
        mostrarAlerta(dados.mensagem || 'Credenciais inválidas.', 'danger');
    }
});

function mostrarPainel() {
    document.getElementById('telaAuth').classList.add('oculto');
    document.getElementById('telaSistema').classList.remove('oculto');
    document.getElementById('btnSair').classList.remove('oculto');
}

function logout() {
    localStorage.removeItem('jwt_hogwarts');
    document.getElementById('telaAuth').classList.remove('oculto');
    document.getElementById('telaSistema').classList.add('oculto');
    document.getElementById('btnSair').classList.add('oculto');
}

function getHeadersAuth() {
    return {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${localStorage.getItem('jwt_hogwarts')}`
    };
}

async function carregarProfessores() {
    const resposta = await fetch(`${API_URL}/professores`, {
        headers: getHeadersAuth()
    });

    if (resposta.status === 401) {
        logout();
        mostrarAlerta('Sessão expirada. Faça login novamente.', 'warning');
        return;
    }

    const professores = await resposta.json();
    const tbody = document.getElementById('tabelaProfessores');
    tbody.innerHTML = '';

    professores.forEach(prof => {
        const salarioFormatado = Number(prof.salario).toLocaleString('pt-BR', {
            style: 'currency',
            currency: 'BRL'
        });

        tbody.innerHTML += `
            <tr>
                <td>${prof.id}</td>
                <td><strong>${prof.nome}</strong></td>
                <td><span class="etiqueta-casa">${prof.casa}</span></td>
                <td>${prof.materia}</td>
                <td>${salarioFormatado}</td>
                <td class="texto-direita">
                    <button class="botao botao-pequeno botao-editar" onclick="prepararEdicao(${prof.id}, '${prof.nome}', '${prof.casa}', '${prof.materia}', ${prof.salario})">Editar</button>
                    <button class="botao botao-pequeno botao-excluir" onclick="deletarProfessor(${prof.id})">Excluir</button>
                </td>
            </tr>
        `;
    });
}

document.getElementById('formProfessor').addEventListener('submit', async (e) => {
    e.preventDefault();

    const id = document.getElementById('professorId').value;
    const professor = {
        nome: document.getElementById('nome').value.trim(),
        casa: document.getElementById('casa').value,
        materia: document.getElementById('materia').value.trim(),
        salario: parseFloat(document.getElementById('salario').value)
    };

    const url = id ? `${API_URL}/professores/${id}` : `${API_URL}/professores`;
    const metodo = id ? 'PUT' : 'POST';

    const resposta = await fetch(url, {
        method: metodo,
        headers: getHeadersAuth(),
        body: JSON.stringify(professor)
    });

    if (resposta.ok) {
        mostrarAlerta(id ? 'Professor atualizado com sucesso!' : 'Professor cadastrado em Hogwarts!', 'success');
        limparFormulario();
        carregarProfessores();
    } else {
        const erro = await resposta.json();
        mostrarAlerta(erro.mensagem || 'Erro ao salvar professor.', 'danger');
    }
});

function prepararEdicao(id, nome, casa, materia, salario) {
    document.getElementById('professorId').value = id;
    document.getElementById('nome').value = nome;
    document.getElementById('casa').value = casa;
    document.getElementById('materia').value = materia;
    document.getElementById('salario').value = salario;

    document.getElementById('tituloForm').textContent = `Editando Professor #${id}`;
    document.getElementById('btnSalvar').textContent = 'Atualizar Professor';
    document.getElementById('btnCancelarEdicao').classList.remove('oculto');
}

function limparFormulario() {
    document.getElementById('formProfessor').reset();
    document.getElementById('professorId').value = '';
    document.getElementById('tituloForm').textContent = 'Cadastrar Professor';
    document.getElementById('btnSalvar').textContent = 'Salvar Professor';
    document.getElementById('btnCancelarEdicao').classList.add('oculto');
}

async function deletarProfessor(id) {
    if (!confirm('Tem certeza que deseja remover este professor de Hogwarts?')) return;

    const resposta = await fetch(`${API_URL}/professores/${id}`, {
        method: 'DELETE',
        headers: getHeadersAuth()
    });

    if (resposta.ok) {
        mostrarAlerta('Professor removido com sucesso!', 'success');
        carregarProfessores();
    } else {
        mostrarAlerta('Erro ao remover professor.', 'danger');
    }
}