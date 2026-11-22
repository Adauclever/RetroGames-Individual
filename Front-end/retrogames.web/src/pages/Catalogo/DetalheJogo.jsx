import {useCallback} from 'react'
import {Link,useLocation,useParams} from 'react-router-dom'
import {jogoApi} from '../../api/servicos'
import {useConsulta} from '../../lib/useConsulta'
import {formatarPreco} from '../../lib/formato'
import {Carregando,MensagemErro} from '../../components/MensagensEstado'
export default function DetalheJogo(){
  const {id}=useParams(), {state}=useLocation()
  const {dados:j,erro,carregando,tentar}=useConsulta(useCallback(signal=>jogoApi.buscarPorId(id,signal),[id]))
  return <><Link to={'/'+(state?.search||'')}>Voltar ao catálogo</Link>{carregando?<Carregando/>:erro?<MensagemErro mensagem={erro} aoTentar={tentar}/>:<article className="mt-4"><h1>{j.nome}</h1><p>{j.nomePlataforma} · {j.anoLancamento} · {j.descricaoCondicao}</p><p>{j.generos.map(g=>g.nome).join(', ')}</p><p>{j.descricao}</p><strong>{formatarPreco(j.preco)}</strong><p>{j.estoque ? 'Estoque: '+j.estoque : 'Esgotado'}</p></article>}</>
}
