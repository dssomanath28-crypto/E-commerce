@Injectable({ providedIn: 'root' })
export class CartService {

  constructor(private http: HttpClient) {}

  addToCart(item: any) {
    return this.http.post('https://localhost:5001/api/cart', item);
  }
}