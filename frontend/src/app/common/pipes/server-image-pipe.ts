import { Pipe, PipeTransform } from "@angular/core";
import { getServerImageFullPath } from "@common/utils/getServerImageFullPath";

@Pipe({ name: 'serverImage' })
export class ServerImagePipe implements PipeTransform {
  transform(path: string | null | undefined): string {
    return path ? getServerImageFullPath(path) : ''
  }
}