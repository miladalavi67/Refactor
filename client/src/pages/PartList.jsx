import { useState, useEffect } from 'react'
import * as partsApi from '../api/parts'
import PartList from './PartList'
import PartEdit from '../components/PartEdit'

export default function PartsPage() {
  const [view, setView] = useState('list')
  const [parts, setParts] = useState([])
  const [loading, setLoading] = useState(true)
  const [selectedPart, setSelectedPart] = useState(null)

  useEffect(() => {
    loadParts()
  }, [])

  async function loadParts() {
    setLoading(true)
    try {
      const data = await partsApi.getList()
      setParts(data)
    } catch (error) {
      console.error('Failed to load parts:', error)
    } finally {
      setLoading(false)
    }
  }

  function handleEdit(part) {
    setSelectedPart(part)
    setView('edit')
  }

  function handleBack() {
    setView('list')
    setSelectedPart(null)
  }

  if (view === 'edit' && selectedPart) {
    return (
      <PartEdit
        part={selectedPart}
        onSave={async () => {
          setView('list')
          setSelectedPart(null)
          await loadParts()
        }}
        onBack={handleBack}
      />
    )
  }

  return (
    <PartList
      parts={parts}
      loading={loading}
      onEdit={handleEdit}
      onAdd={() => {
        setSelectedPart(null)
        setView('edit')
      }}
    />
  )
}
