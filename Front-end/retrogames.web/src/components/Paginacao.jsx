export default function Paginacao({pagina,totalPaginas,aoMudar}){
  if(totalPaginas<=1) return null
  return <nav aria-label="Páginas do catálogo" className="d-flex flex-wrap gap-1 my-4"><button disabled={pagina<=1} onClick={()=>aoMudar(pagina-1)}>Anterior</button>{Array.from({length:totalPaginas},(_,i)=>i+1).map(n=><button key={n} aria-current={n===pagina?'page':undefined} disabled={n===pagina} onClick={()=>aoMudar(n)}>{n}</button>)}<button disabled={pagina>=totalPaginas} onClick={()=>aoMudar(pagina+1)}>Próxima</button></nav>
}
