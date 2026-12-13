import { Component, inject } from "@angular/core";
import { ProductPageApi } from "./product-page-api";
import { ActivatedRoute } from "@angular/router";
import { toSignal } from "@angular/core/rxjs-interop";
import { map } from "rxjs";
import { NgOptimizedImage } from "@angular/common";
import { ServerImagePipe } from "@common/pipes/server-image-pipe";

@Component({
  selector: 'product-page',
  templateUrl: './product-page.html',
  imports: [NgOptimizedImage, ServerImagePipe]
})
export class ProductPage {
  productApi = inject(ProductPageApi)
  route = inject(ActivatedRoute)

  productId = toSignal(this.route.paramMap.pipe(map(params => params.get('id'))))

  product = toSignal(this.productApi.getProductById(Number(this.productId())))
}