import { environment } from "@root/environments/environment"

export function getServerImageFullPath(key: string) {
  return `${environment.apiUrl}/Product/image/${key}`
}