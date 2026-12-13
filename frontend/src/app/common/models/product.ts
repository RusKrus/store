import { CategoryLabel } from "@common/constants/product-categories"

export type Product = {
  id: number
  name: string
  description: string
  price: number
  quantity: number
  category: CategoryLabel
  images: ProductImage[]
}

export type ProductImage = {
  id: number
  imageUrl: string
  description: string
}