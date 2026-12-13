import { environment } from "@root/environments/environment"

export function getServerImageFullPath(path: string) {
  console.log(path)
  if (path.startsWith('http://') || path.startsWith('https://')) return path
  else return `${environment.baseUrl}/${path}`
}