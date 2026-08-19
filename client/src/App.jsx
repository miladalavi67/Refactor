import { BrowserRouter, Routes, Route } from 'react-router-dom'
import PartList from './pages/PartList'
import Layout from './components/Layout'

function App() {
  return (
    <BrowserRouter>
      <Layout>
        <Routes>
          <Route path="/" element={<PartList />} />
        </Routes>
      </Layout>
    </BrowserRouter>
  )
}

export default App
