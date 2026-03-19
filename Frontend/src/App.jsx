import { useState, useEffect } from 'react'
import './App.css'

const API_URL = 'http://localhost:5001/api/users' // Match backend launchSettings.json

function App() {
  const [users, setUsers] = useState([])
  const [formData, setFormData] = useState({ name: '', email: '', role: 'User' })
  const [editingId, setEditingId] = useState(null)
  const [loading, setLoading] = useState(false)

  useEffect(() => {
    fetchUsers()
  }, [])

  const fetchUsers = async () => {
    setLoading(true)
    try {
      const response = await fetch(API_URL)
      const data = await response.json()
      setUsers(data)
    } catch (error) {
      console.error('Error fetching users:', error)
    } finally {
      setLoading(false)
    }
  }

  const handleInputChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value })
  }

  const handleSubmit = async (e) => {
    e.preventDefault()
    const method = editingId ? 'PUT' : 'POST'
    const url = editingId ? `${API_URL}/${editingId}` : API_URL

    try {
      const response = await fetch(url, {
        method,
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(formData)
      })

      if (response.ok) {
        setFormData({ name: '', email: '', role: 'User' })
        setEditingId(null)
        fetchUsers()
      } else {
        const errorData = await response.json()
        alert('Error: ' + JSON.stringify(errorData.errors || errorData))
      }
    } catch (error) {
      console.error('Error saving user:', error)
    }
  }

  const handleEdit = (user) => {
    setEditingId(user.id)
    setFormData({ name: user.name, email: user.email, role: user.role })
  }

  const handleDelete = async (id) => {
    if (!window.confirm('Are you sure?')) return
    try {
      await fetch(`${API_URL}/${id}`, { method: 'DELETE' })
      fetchUsers()
    } catch (error) {
      console.error('Error deleting user:', error)
    }
  }

  return (
    <div className="App">
      <h1>User Matrix</h1>
      
      <div className="form-container glass-card">
        <h2>{editingId ? 'Update User' : 'Create New User'}</h2>
        <form onSubmit={handleSubmit}>
          <input 
            name="name" 
            placeholder="Name" 
            value={formData.name} 
            onChange={handleInputChange} 
            required 
          />
          <input 
            name="email" 
            placeholder="Email" 
            type="email"
            value={formData.email} 
            onChange={handleInputChange} 
            required 
          />
          <input 
            name="role" 
            placeholder="Role (e.g. Admin, User)" 
            value={formData.role} 
            onChange={handleInputChange} 
            required 
          />
          <button type="submit" className="btn btn-primary">
            {editingId ? 'Update User' : 'Add User'}
          </button>
          {editingId && (
            <button type="button" className="btn btn-danger" onClick={() => { setEditingId(null); setFormData({ name: '', email: '', role: 'User' }) }}>
              Cancel
            </button>
          )}
        </form>
      </div>

      {loading ? <p>Loading quantum data...</p> : (
        <div className="user-grid">
          {users.map(user => (
            <div key={user.id} className="user-card glass-card">
              <div className="role-badge">{user.role}</div>
              <h3>{user.name}</h3>
              <p>{user.email}</p>
              <div style={{ marginTop: '1rem' }}>
                <button className="btn btn-primary" onClick={() => handleEdit(user)}>Edit</button>
                <button className="btn btn-danger" onClick={() => handleDelete(user.id)}>Delete</button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}

export default App
