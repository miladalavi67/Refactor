import { useState, useEffect } from 'react'
import * as partsApi from '../api/parts'

export default function PartList({ parts, loading, onEdit, onAdd }) {
  const [search, setSearch] = useState('')
  const [onlyLowStock, setOnlyLowStock] = useState(false)
  const [data, setData] = useState([])
  const [page, setPage] = useState(0)
  const [total, setTotal] = useState(0)
  const pageSize = 10

  useEffect(() => {
    loadParts()
  }, [search, onlyLowStock, page])

  async function loadParts() {
    try {
      const result = await partsApi.getList(search, onlyLowStock, page, pageSize)
      setData(result.items || result)
      setTotal(result.totalCount || 0)
    } catch (error) {
      console.error('Failed to load parts:', error)
    }
  }

  const totalPages = Math.ceil(total / pageSize)

  return (
    <div className="card">
      <div className="card-header">
        <h2>مدیریت قطعات</h2>
        <button className="btn btn-primary" onClick={onAdd}>
          + قطعه جدید
        </button>
      </div>

      <div style={{ display: 'flex', gap: '12px', marginBottom: '20px' }}>
        <input
          type="text"
          className="search-box"
          placeholder="جستجوی قطعه..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
        <label style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
          <input
            type="checkbox"
            checked={onlyLowStock}
            onChange={(e) => setOnlyLowStock(e.target.checked)}
          />
          فقط قطعات کم‌موجودی
        </label>
      </div>

      {loading ? (
        <p>در حال بارگذاری...</p>
      ) : (
        <>
          <table className="table">
            <thead>
              <tr>
                <th>کد قطعه</th>
                <th>نام قطعه</th>
                <th>قیمت واحد</th>
                <th>موجودی</th>
                <th>حداقل موجودی</th>
                <th>وضعیت</th>
                <th>عملیات</th>
              </tr>
            </thead>
            <tbody>
              {data.length === 0 ? (
                <tr>
                  <td colSpan="7" style={{ textAlign: 'center' }}>
                    قطعه‌ای یافت نشد
                  </td>
                </tr>
              ) : (
                data.map(part => (
                  <tr key={part.partId}>
                    <td>{part.partCode}</td>
                    <td>{part.partName}</td>
                    <td>{part.unitPrice?.toLocaleString('fa-IR')}</td>
                    <td>
                      <span className={part.isLowStock ? 'badge badge-warning' : 'badge badge-success'}>
                        {part.stockQty}
                      </span>
                    </td>
                    <td>{part.minStockQty}</td>
                    <td>
                      <span className={part.isActive ? 'badge badge-success' : 'badge badge-danger'}>
                        {part.isActive ? 'فعال' : 'غیرفعال'}
                      </span>
                    </td>
                    <td>
                      <button className="btn btn-secondary" onClick={() => onEdit(part)}>
                        ویرایش
                      </button>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>

          <div className="pagination">
            <button disabled={page === 0} onClick={() => setPage(p => p - 1)}>
              قبلی
            </button>
            <span style={{ padding: '8px 12px' }}>
              صفحه {page + 1} از {totalPages || 1}
            </span>
            <button disabled={page >= totalPages - 1} onClick={() => setPage(p => p + 1)}>
              بعدی
            </button>
          </div>
        </>
      )}
    </div>
  )
}
