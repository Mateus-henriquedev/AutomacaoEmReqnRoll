#language: pt 

Funcionalidade: CRUD de Filme

Cenario: Cadastro Filme Valido

Dado que tenha um tenha realizado o login com dados validos
E que tenha um payload de API filme 
Quando realizo uma requisicao POST de Filme
Entao valido que o status code 201 no response 
E valido que no campo "categoria" possua o valor "Comedia"
E armazena o id do filme no contexto