import { useEffect, useState } from 'react'
import './App.css'

interface PaymentIncident {
  transactionId: string
  amount: number
  currency: string
  paymentGateway: string
  status: string
  errorCode: string
  errorMessage: string
  severity: string
  recommendedAction: string
}

interface Analysis {
  transactionId: string
  analysisSource: string
  analysis: string
  recommendedAction: string
}

function App() {
  const [incidents, setIncidents] = useState<PaymentIncident[]>([])
  const [analysis, setAnalysis] = useState<Analysis | null>(null)
  const [loading, setLoading] = useState(true)
  const [analyzing, setAnalyzing] = useState('')
  const [error, setError] = useState('')
  const [search, setSearch] = useState('')

  useEffect(() => {
    const controller = new AbortController()

    fetch('/api/payment-incidents', {
      signal: controller.signal
    })
      .then(response => {
        if (!response.ok) throw new Error()
        return response.json()
      })
      .then(data => setIncidents(data))
      .catch(() => {
        if (!controller.signal.aborted) {
          setError('Unable to load payment incidents.')
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })

    return () => controller.abort()
  }, [])

  async function analyzeIncident(id: string) {
    setAnalyzing(id)
    setError('')
    setAnalysis(null)

    try {
      const response = await fetch(
        `/api/payment-incidents/${encodeURIComponent(id)}/analyze`,
        { method: 'POST' }
      )

      if (!response.ok) throw new Error()

      const result: Analysis = await response.json()
      setAnalysis(result)
    } catch {
      setError('Unable to analyze this incident.')
    } finally {
      setAnalyzing('')
    }
  }

  const filteredIncidents = incidents.filter(item =>
    `${item.transactionId} ${item.errorCode} ${item.status}`
      .toLowerCase()
      .includes(search.trim().toLowerCase())
  )

  const highSeverity = incidents.filter(
    item => item.severity === 'High'
  ).length

  const mediumSeverity = incidents.filter(
    item => item.severity === 'Medium'
  ).length

  return (
    <main className="dashboard">
      <header>
        <h1>PayFaultLens</h1>
        <p>Payment Incident Investigation Dashboard</p>
      </header>

      <section className="summary">
        <div className="card">
          <span>Total Incidents</span>
          <h2>{incidents.length}</h2>
        </div>

        <div className="card high">
          <span>High Severity</span>
          <h2>{highSeverity}</h2>
        </div>

        <div className="card medium">
          <span>Medium Severity</span>
          <h2>{mediumSeverity}</h2>
        </div>
      </section>

      <section className="incident-panel">
        <h2>Payment Incidents</h2>

        <input
          type="search"
          aria-label="Search payment incidents"
          placeholder="Search transaction ID, error or status..."
          value={search}
          onChange={event => setSearch(event.target.value)}
        />

        {loading && <p>Loading incidents...</p>}
        {error && <p role="alert">{error}</p>}

        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>Transaction</th>
                <th>Amount</th>
                <th>Gateway</th>
                <th>Status</th>
                <th>Error Code</th>
                <th>Severity</th>
                <th>Action</th>
              </tr>
            </thead>

            <tbody>
              {filteredIncidents.map(item => (
                <tr key={item.transactionId}>
                  <td>{item.transactionId}</td>

                  <td>
                    {item.amount.toLocaleString('en-IN', {
                      style: 'currency',
                      currency: item.currency
                    })}
                  </td>

                  <td>{item.paymentGateway}</td>
                  <td>{item.status}</td>
                  <td>{item.errorCode}</td>

                  <td>
                    <span className={
                      `badge ${item.severity.toLowerCase()}`
                    }>
                      {item.severity}
                    </span>
                  </td>

                  <td>
                    <button
                      disabled={Boolean(analyzing)}
                      onClick={() =>
                        analyzeIncident(item.transactionId)
                      }
                    >
                      {analyzing === item.transactionId
                        ? 'Analyzing...'
                        : 'Analyze'}
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {!loading && !error && filteredIncidents.length === 0 &&
          <p>No matching incidents found.</p>
        }
      </section>

      {analysis && (
        <section className="analysis-panel" aria-live="polite">
          <h2>Incident Analysis</h2>
          <h3>{analysis.transactionId}</h3>
          <p>Source: {analysis.analysisSource}</p>

          <h3>Probable Root Cause</h3>
          <p>{analysis.analysis}</p>

          <h3>Recommended Action</h3>
          <p>{analysis.recommendedAction}</p>
        </section>
      )}
    </main>
  )
}

export default App