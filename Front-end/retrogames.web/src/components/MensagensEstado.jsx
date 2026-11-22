export function Carregando(){return <p role="status">Carregando…</p>}
export function MensagemErro({mensagem,aoTentar}){return <div role="alert" className="alert alert-danger">{mensagem} <button className="btn btn-outline-dark btn-sm" onClick={aoTentar}>Tentar novamente</button></div>}
export function EstadoVazio(){return <p>Nenhum jogo encontrado.</p>}
