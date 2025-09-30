import { Injectable } from '@angular/core';
import { HttpCommonRequestService } from './http-common-request.service';
import { ChangePasswordModel } from '../_models/login';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class LoginService extends HttpCommonRequestService {
  constructor(http: HttpClient) {
    super(http);   // ✅ pass HttpClient to base class
  }
  userLogin<T>(body: any) {
    debugger;
    const url = "/api/Login/Login";
    return this.makePostRequest<T>(url, body);
  }

  storeToken(tokenValue: string) {
    sessionStorage.setItem('Jwt_token', tokenValue);
  }

  getToken() {
    return sessionStorage.getItem('Jwt_token');
  }

  getUserName<T>(EmpId : number){
    const url =`/api/Login/GetUserName?Id=`+EmpId;
    return this.makeGetRequestByParameter<T>(url);
  }

    changePassword<T>(body: any) {
    const url = `/api/Login/ChangePassword`;
    return this.makePostRequest<ChangePasswordModel>(url, body)
  }
}

