import { http } from './http'

export interface UploadResponse {
  fileName: string
  url: string
}

export interface AnalyzeResult {
  approved: boolean
  message: string
  tags: string[]
  generatedDescription: string
  issues: string[]
}

export interface AiProductContext {
  title?: string
  categoryName?: string
  condition?: string
  price?: number
}

export async function uploadImage(formData: FormData): Promise<UploadResponse> {
  const res = await http.post('/upload/images', formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
  })
  const data = res.data as UploadResponse & { Url?: string; FileName?: string }
  return {
    fileName: data.fileName ?? data.FileName ?? '',
    url: data.url ?? data.Url ?? '',
  }
}

export async function uploadAvatar(formData: FormData): Promise<UploadResponse> {
  const res = await http.post('/upload/avatar', formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
  })
  const data = res.data as UploadResponse & { Url?: string; FileName?: string }
  return {
    fileName: data.fileName ?? data.FileName ?? '',
    url: data.url ?? data.Url ?? '',
  }
}

export async function uploadFile(formData: FormData): Promise<UploadResponse> {
  const res = await http.post('/upload/files', formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
  })
  const data = res.data as UploadResponse & { Url?: string; FileName?: string }
  return {
    fileName: data.fileName ?? data.FileName ?? '',
    url: data.url ?? data.Url ?? '',
  }
}

export async function analyzeImage(imageUrl: string, context?: AiProductContext): Promise<AnalyzeResult> {
  const res = await http.post('/ai/analyze/image', {
    imageUrl,
    title: context?.title,
    categoryName: context?.categoryName,
    condition: context?.condition,
    price: context?.price,
  })
  const data = res.data as AnalyzeResult & {
    Approved?: boolean
    Message?: string
    Tags?: string[]
    GeneratedDescription?: string
    Issues?: string[]
  }
  return {
    approved: data.approved ?? data.Approved ?? true,
    message: data.message ?? data.Message ?? '',
    tags: data.tags ?? data.Tags ?? [],
    generatedDescription: data.generatedDescription ?? data.GeneratedDescription ?? '',
    issues: data.issues ?? data.Issues ?? [],
  }
}

export async function generateDescriptionFromImage(
  imageUrl: string,
  context?: AiProductContext,
): Promise<string> {
  const res = await http.post('/ai/generate/description', {
    imageUrl,
    title: context?.title,
    categoryName: context?.categoryName,
    condition: context?.condition,
    price: context?.price,
  })
  const data = res.data as { description?: string; Description?: string }
  return data.description ?? data.Description ?? ''
}
