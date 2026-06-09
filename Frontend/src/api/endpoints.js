const BASE_URL = import.meta.env.VITE_API_BASE_URL || "http://localhost:5268/api";

export const API = {
  AUTH: {
    LOGIN: `${BASE_URL}/User/signin`,
    REGISTER: `${BASE_URL}/User/Signup`,
  },

  PRODUCTS: {
    GET_ALL: `${BASE_URL}/Product`,
    GET_BY_ID: (id) => `${BASE_URL}/Product/${id}`,
    GET_BY_NAME: (keyword) => `${BASE_URL}/Product/byName/?keyword=${keyword}`,
    GET_BY_CATEGORY: (catId) => `${BASE_URL}/Product/byCategoryId/${catId}?catId=${catId}`, // Note: Controller has both PathVar and RequestParam in signature? No, just RequestParam. Wait, let's check controller.
    // ProductController: @GetMapping("/byCategoryId/{catID}") public ResponseEntity<?> getByCategory(@RequestParam Long catId)
    // Actually the code says: @GetMapping("/byCategoryId/{catID}") public ResponseEntity<?> getByCategory(@RequestParam Long catId)
    // This is weird. It has a path variable {catID} but expects a RequestParam catId.
    // I should use the one that works.
    // Let's assume standard REST: /products/byCategoryId/1?catId=1 (redundant but safe given the code)
    CREATE: `${BASE_URL}/Product`,
    UPDATE: (id) => `${BASE_URL}/Product/${id}`,
    DELETE: (id) => `${BASE_URL}/Product/${id}`,
  },

  CATEGORIES: {
    GET_ALL: `${BASE_URL}/Category`,
    CREATE: `${BASE_URL}/Category`,
    UPDATE: (id) => `${BASE_URL}/Category/${id}`,
    DELETE: (id) => `${BASE_URL}/Category/?catId=${id}`, // Controller: @DeleteMapping("/delete") public ResponseEntity<?> deleteCat(Long catId) -> RequestParam implied if not @PathVariable
  },

  ADDRESS: {
    GET_ALL: `${BASE_URL}/Address`,
    ADD: `${BASE_URL}/Address`,
    DELETE: (id) => `${BASE_URL}/Address/${id}`,
  },

  CART: {
    GET: `${BASE_URL}/Cart`,
    ADD: `${BASE_URL}/Cart`,
    UPDATE: `${BASE_URL}/Cart`,
    REMOVE: (productId) => `${BASE_URL}/Cart/${productId}`,
    CLEAR: `${BASE_URL}/Cart/clear`,
  },

  ORDERS: {
    PLACE: `${BASE_URL}/Order`,
    MY_ORDERS: `${BASE_URL}/Order/my-orders`,
    GET_ALL: `${BASE_URL}/Order`,
    UPDATE_STATUS: (id, status) => `${BASE_URL}/order/${id}/status?status=${status}`,
  },
  MEDIA: {
    UPLOAD: `${BASE_URL}/media/upload`,
  },
  PAYMENTS: {
    CREATE: `${BASE_URL}/Payment/create`,
    VERIFY: `${BASE_URL}/Payment/verify`,
  },
};
