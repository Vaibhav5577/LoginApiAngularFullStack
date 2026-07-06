import { Injectable } from '@angular/core';
import { jwtDecode } from 'jwt-decode';

@Injectable({
  providedIn: 'root'
})
export class JwtService {

  getEmail(token: string): string {
    const payload: any = jwtDecode(token);

    return payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress']
  }

  getRole(token: string): string {

    const payload: any = jwtDecode(token);

    return payload[
      'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
    ];
  }
  
  constructor() { }
}
