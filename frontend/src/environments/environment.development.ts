export const environment = {
  baseUrl: 'http://localhost:5299',
  get apiUrl() {  
    return `${this.baseUrl}/api` 
  },
};
