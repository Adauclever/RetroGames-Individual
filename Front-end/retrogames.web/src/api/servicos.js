import api from './api'
async function consultar(rota, params, signal){
  const resposta = await api.get(rota,{params,signal})
  return resposta.data.data
}
export const jogoApi = { listar:(params,signal)=>consultar('/Jogo',params,signal), buscarPorId:(id,signal)=>consultar('/Jogo/'+encodeURIComponent(id),{},signal) }
export const plataformaApi = { listar:signal=>consultar('/Plataforma',{},signal) }
export const generoApi = { listar:signal=>consultar('/Genero',{},signal) }
export const condicaoJogoApi = { listar:signal=>consultar('/CondicaoJogo',{},signal) }
