import { HttpClient } from "@angular/common/http"
import { inject, Service } from "@angular/core"
import { Product } from "@common/models/product"

const ProductPagePaths = {
  getSingleProductPath: (id: number) => `/Product/${id}`
}

@Service()
export class ProductPageApi {
  httpClient = inject(HttpClient)

  getProductById(id: number) {
    return this.httpClient.get<Product>(ProductPagePaths.getSingleProductPath(id))
  }
}