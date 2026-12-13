import { Pipe, PipeTransform } from "@angular/core";
import { getServerImageFullPath } from "@app/pages/product-page/utils/getServerImageFullPath";

@Pipe({ name: 'productServerImage' })
export class ServerImagePipe implements PipeTransform {
  transform(key: string | null | undefined): string {
    console.log(getServerImageFullPath(key!))
    return key ? getServerImageFullPath(key) : ''
  }
}