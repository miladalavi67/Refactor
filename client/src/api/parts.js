export async function getList() {
  const response = await fetch('/api/parts')
  return response.json()
}

export async function getById(id) {
  const response = await fetch(`/api/parts/${id}`)
  return response.json()
}

export async function createPart(data) {
  const response = await fetch('/api/parts', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data)
  })
  return response.json()
}

export async function updatePart(id, data) {
  const response = await fetch(`/api/parts/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data)
  })
  return response.json()
}

export async function deletePart(id) {
  const response = await fetch(`/api/parts/${id}`, {
    method: 'DELETE'
  })
  return response.json()
}

export async function getActiveLookup() {
  const response = await fetch('/api/parts/lookup/active')
  return response.json()
}
