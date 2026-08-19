import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import * as partsApi from '../api/parts'

export default function PartEdit({ part, onSave, onBack }) {
  const [form, setForm] = useState({
    partCode: '',
    partName: '',
    unitPrice: 0,
    stockQty: 0,
    minStockQty: 0,
    isActive: true
  })

  useEffect(() => {
    if (part) {
      setForm({
        partCode: part.partCode || '',
        partName: part.partName || '',
        unitPrice: part.unitPrice || 0,
        stockQty: part.stockQty || 0,
        minStockQty: part.minStockQty || 0,
        isActive: part.isActive ?? true
      })
    }
  }, [part])

  function handleChange(e) {
    const { name, value, type, checked } = e.target
    setForm(prev => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : value
    }))
  }

  async function handleSubmit(e) {
    e.preventDefault()
    if (part) {
      await partsApi.updatePart(part.partId, form)
    } else {
      await partsApi.createPart(form)
    }
    onSave()
  }

  return (
    <div className="card">
      <div className="card-header">
        <h2>{part ? 'ویرایش قطعه' : 'افزودن قطعه جدید'}</h2>
        <button className="btn btn-secondary" onClick={onBack}>
          بازگشت
        </button>
      </div>

      <form onSubmit={handleSubmit}>
        <div className="form-group">
          <label>کد قطعه</label>
          <input
            type="text"
            name="partCode"
            value={form.partCode}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>نام قطعه</label>
          <input
            type="text"
            name="partName"
            value={form.partName}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>قیمت واحد</label>
          <input
            type="number"
            name="unitPrice"
            value={form.unitPrice}
            onChange={handleChange}
            required
            min="0"
          />
        </div>

        <div className="form-group">
          <label>موجودی</label>
          <input
            type="number"
            name="stockQty"
            value={form.stockQty}
            onChange={handleChange}
            required
            min="0"
          />
        </div>

        <div className="form-group">
          <label>حداقل موجودی</label>
          <input
            type="number"
            name="minStockQty"
            value={form.minStockQty}
            onChange={handleChange}
            required
            min="0"
          />
        </div>

        <div className="form-group">
          <label>
            <input
              type="checkbox"
              name="isActive"
              checked={form.isActive}
              onChange={handleChange}
            />
            فعال
          </label>
        </div>

        <div style={{ display: 'flex', gap: '12px', marginTop: '24px' }}>
          <button type="submit" className="btn btn-success">
            ذخیره
          </button>
          <button type="button" className="btn btn-secondary" onClick={onBack}>
            انصراف
          </button>
        </div>
      </form>
    </div>
  )
}
