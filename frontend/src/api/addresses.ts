import { http } from './http'

export interface AddressItem {
  addressId: number
  userId: number
  receiverName: string
  phone: string
  province: string
  city: string
  district: string
  detail: string
  isDefault: boolean
  createdAt: string
}

export async function getAddresses() {
  const res = await http.get('/addresses')
  return res.data as AddressItem[]
}

export async function getAddress(id: number) {
  const res = await http.get(`/addresses/${id}`)
  return res.data as AddressItem
}

export async function createAddress(data: CreateAddressRequest) {
  const res = await http.post('/addresses', data)
  return res.data as AddressItem
}

export async function updateAddress(id: number, data: UpdateAddressRequest) {
  const res = await http.put(`/addresses/${id}`, data)
  return res.data as AddressItem
}

export async function deleteAddress(id: number) {
  const res = await http.delete(`/addresses/${id}`)
  return res.data
}

export async function setDefaultAddress(id: number) {
  const res = await http.post(`/addresses/${id}/default`)
  return res.data
}

export interface CreateAddressRequest {
  receiverName: string
  phone: string
  province: string
  city: string
  district: string
  detail: string
  isDefault: boolean
}

export interface UpdateAddressRequest {
  receiverName?: string
  phone?: string
  province?: string
  city?: string
  district?: string
  detail?: string
  isDefault: boolean
}
