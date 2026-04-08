@Injectable({ providedIn: 'root' })
export class ProductService {
  api = 'https://localhost:5001/api/products';

  constructor(private http: HttpClient) {}

  getProducts() {
    return this.http.get<any[]>(this.api);
  }
}