import {Link,useLocation} from 'react-router-dom'
import {formatarPreco} from '../lib/formato'
export default function CardJogo({jogo}){
  const {search} = useLocation()
  return <article className="card h-100"><div className="card-body"><small>{jogo.nomePlataforma} · {jogo.anoLancamento}</small><h2 className="h4 mt-2"><Link to={'/jogos/'+jogo.id} state={{search}}>{jogo.nome}</Link></h2><p>{jogo.descricaoCondicao} · {jogo.generos.join(', ')}</p><strong>{formatarPreco(jogo.preco)}</strong> {jogo.estoque===0 && <span className="badge text-bg-secondary">Esgotado</span>}</div></article>
}
