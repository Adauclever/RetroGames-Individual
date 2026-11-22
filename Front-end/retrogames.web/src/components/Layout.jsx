import {Link, NavLink, Outlet} from 'react-router-dom'
export default function Layout(){
  return <div className="min-vh-100 d-flex flex-column"><nav className="navbar navbar-dark bg-dark"><div className="container justify-content-start gap-4"><Link className="navbar-brand" to="/">RetroGames</Link><NavLink className="text-light" to="/">Catálogo</NavLink></div></nav><main className="container py-5 flex-grow-1"><Outlet/></main><footer className="border-top py-3 text-center">RetroGames</footer></div>
}
