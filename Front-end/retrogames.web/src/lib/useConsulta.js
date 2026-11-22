import {useEffect,useState} from 'react'
import {obterMensagemErro} from '../api/erros'
export function useConsulta(consultar){
  const [resultado,definir] = useState({})
  const [tentativa,repetir] = useState(0)
  useEffect(()=>{
    const controle = new AbortController()
    consultar(controle.signal).then(dados=>{
      if (!controle.signal.aborted) definir({dados,consultar,tentativa})
    }).catch(falha=>{
      if (!controle.signal.aborted) definir({erro:obterMensagemErro(falha),consultar,tentativa})
    })
    return ()=>controle.abort()
  },[consultar,tentativa])
  return {...resultado,carregando:resultado.consultar!==consultar || resultado.tentativa!==tentativa, tentar:()=>repetir(n=>n+1)}
}
