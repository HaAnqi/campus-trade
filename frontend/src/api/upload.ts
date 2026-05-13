import request from './request'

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
  return request.post('/api/upload/images', formData, {
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

export async function uploadImages(formData: FormData): Promise<UploadResponse[]> {
  return request.post('/api/upload/images/batch', formData, {
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

export async function analyzeImage(imageUrl: string): Promise<AnalyzeResult> {
  return request.post('/api/ai/analyze', { imageUrl })
}

export async function analyzeText(text: string): Promise<{ safe: boolean; reason?: string }> {
  return request.post('/api/ai/analyze/text', { text })
}

export async function generateDescription(
  title: string,
  images: { imageUrl: string; objects: string[] }[]
): Promise<DescriptionResult> {
  return request.post('/api/ai/generate-description', { title, images })
}
