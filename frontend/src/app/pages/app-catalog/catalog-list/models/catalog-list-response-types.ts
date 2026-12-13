import { Product } from "@common/models/product"
import { CommonPaginatedResponse } from "@common/models/request"

export type ProductsResponse = CommonPaginatedResponse<Product>