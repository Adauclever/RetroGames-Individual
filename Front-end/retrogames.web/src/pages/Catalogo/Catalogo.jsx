import {useCallback} from 'react'
import {useSearchParams} from 'react-router-dom'
import {jogoApi,generoApi,plataformaApi} from '../../api/servicos'
import {useConsulta} from '../../lib/useConsulta'
import {Carregando,MensagemErro,EstadoVazio} from '../../components/MensagensEstado'
import CardJogo from '../../components/CardJogo'
import Paginacao from '../../components/Paginacao'
const listarFiltros = signal=>Promise.all([plataformaApi.listar(signal),generoApi.listar(signal)])
export default function Catalogo(){
  const [params,definir] = useSearchParams()
  const busca=params.get('busca')||'', idPlataforma=params.get('idPlataforma')||'', idGenero=params.get('idGenero')||''
  const pagina=Math.max(1,parseInt(params.get('pagina'),10)||1)
  const filtros=useConsulta(listarFiltros)
  const jogos=useConsulta(useCallback(signal=>jogoApi.listar({busca,idPlataforma:idPlataforma||undefined,idGenero:idGenero||undefined,pagina,tamanhoPagina:12},signal),[busca,idPlataforma,idGenero,pagina]))
  function mudar(campo,valor){
    const copia=new URLSearchParams(params)
    if(valor) copia.set(campo,valor); else copia.delete(campo)
    if(campo!=='pagina') copia.delete('pagina')
    definir(copia)
  }
  return <><h1>Catálogo de jogos</h1><div className="row g-3 my-3"><label className="col-md-6">Buscar por nome<input className="form-control" value={busca} onChange={e=>mudar('busca',e.target.value)}/></label>{[['Plataforma','idPlataforma',idPlataforma],['Gênero','idGenero',idGenero]].map(([titulo,campo,valor],i)=><label className="col-md-3" key={campo}>{titulo}<select className="form-select" value={valor} onChange={e=>mudar(campo,e.target.value)}><option value="">Todos</option>{filtros.dados?.[i].map(x=><option key={x.id} value={x.id}>{x.nome}</option>)}</select></label>)}</div>
    {filtros.erro && <MensagemErro mensagem={filtros.erro} aoTentar={filtros.tentar}/>}
    {jogos.carregando ? <Carregando/> : jogos.erro ? <MensagemErro mensagem={jogos.erro} aoTentar={jogos.tentar}/> : <>{!jogos.dados.itens.length && <EstadoVazio/>}<div className="row g-3">{jogos.dados.itens.map(j=><div key={j.id} className="col-md-6 col-lg-4"><CardJogo jogo={j}/></div>)}</div><Paginacao pagina={pagina} totalPaginas={jogos.dados.totalPaginas} aoMudar={n=>mudar('pagina',n)}/></>}
  </>
}
