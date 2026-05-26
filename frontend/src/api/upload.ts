import { http } from './http'

export interface UploadResponse {
  fileName: string
  url: string
}

export interface AnalyzeResult {
  objects: string[]
  confidence: number
  safe: boolean
}

export interface DescriptionResult {
  description: string
}

export async function uploadImage(formData: FormData): Promise<UploadResponse> {
  return http.post('/upload/images', formData, {
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

export async function uploadImages(formData: FormData): Promise<UploadResponse[]> {
  return http.post('/upload/images/batch', formData, {
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

export async function analyzeImage(imageUrl: string): Promise<AnalyzeResult> {
  return http.post('/ai/analyze', { imageUrl })
}

export async function analyzeText(text: string): Promise<{ safe: boolean; reason?: string }> {
  return http.post('/ai/analyze/text', { text })
}

export async function generateDescription(
  title: string,
  images: { imageUrl: string; objects: string[] }[]
): Promise<DescriptionResult> {
  return http.post('/ai/generate-description', { title, images })
}
