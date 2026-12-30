import test from 'node:test'
import assert from 'node:assert/strict'

const url = 'http://localhost:5173/api/payment-incidents'

async function getIncidents() {
  const response = await fetch(url)
  assert.equal(response.status, 200)
  return response.json()
}

test('API returns an incident list', async () => {
  const data = await getIncidents()
  assert.ok(Array.isArray(data))
})

test('Gateway timeout has high severity', async () => {
  const data = await getIncidents()
  const item = data.find(x => x.transactionId === 'TXN1001')
  assert.ok(item)
  assert.equal(item.errorCode, 'GATEWAY_TIMEOUT')
  assert.equal(item.severity, 'High')
})

test('Insufficient funds has medium severity', async () => {
  const data = await getIncidents()
  const item = data.find(x => x.transactionId === 'TXN1002')
  assert.ok(item)
  assert.equal(item.errorCode, 'INSUFFICIENT_FUNDS')
  assert.equal(item.severity, 'Medium')
})

test('Duplicate payment request is blocked', async () => {
  const data = await getIncidents()
  const item = data.find(x => x.transactionId === 'TXN1003')
  assert.ok(item)
  assert.equal(item.errorCode, 'DUPLICATE_REQUEST')
  assert.equal(item.status, 'Blocked')
})
