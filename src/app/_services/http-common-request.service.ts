import { HttpClient, HttpHeaders, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { Observable, map } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class HttpCommonRequestService {

  genericError = "";
  constructor(public httpClient: HttpClient) {
    this.genericError = "Something went wrong. Please try again later.";
   }

  public makeGetRequest<T>(url:string): Observable<T> {
    let httpsHeaders=new HttpHeaders({
      'content-type': 'application/json',
      'timeOutSeconds':'3000'
    });
    return this.httpClient.get<T>(environment.apiUrl+url, { observe: "response", headers: httpsHeaders}).pipe(
      map((res: HttpResponse<T>) => {
        return res.body;
      })
    );
  }

  public makePostRequest<T>(url: string, body?: any): Observable<T> {
    const httpsHeaders=new HttpHeaders({
      'content-type': 'application/json',
      'timeOutSeconds':'3000'
      });
    return this.httpClient.post<T>(environment.apiUrl+url, body
    );
  }

  public makePutRequest<T>(url: string, body?: any): Observable<T> {
    const httpsHeaders = new HttpHeaders({
      'content-type': 'application/json',
      'timeOutSeconds': '3000',
    });
  
    return this.httpClient.put<T>(environment.apiUrl + url, body, {
      headers: httpsHeaders,
    });
  }
  
  public makeGetRequestById<T>(url: string, id: number): Observable<T> {
    let httpsHeaders=new HttpHeaders({
      'content-type': 'application/json',
      'timeOutSeconds':'3000'
    });
    return this.httpClient.get<T>(environment.apiUrl+url+id, { observe: "response", headers: httpsHeaders}).pipe(
      map((res: HttpResponse<T>) => {
        return res.body;
      })
    );
  }
  public makeGetRequestByParameter<T>(url: string): Observable<T> {
    let httpsHeaders=new HttpHeaders({
      'content-type': 'application/json',
      'timeOutSeconds':'3000'
    });
    return this.httpClient.get<T>(environment.apiUrl+url, { observe: "response", headers: httpsHeaders}).pipe(
      map((res: HttpResponse<T>) => {
        return res.body;
      })
    );
  }

  public makeGetImageRequest(url: string): Observable<HttpResponse<Blob>> {
    let httpsHeaders = new HttpHeaders({
      'timeOutSeconds': '3000'
    });
  
    return this.httpClient.get<Blob>(environment.apiUrl + url, {
      observe: 'response',
      responseType: 'blob' as 'json',
      headers: httpsHeaders
    });
  }
  // public makeGetFileRequest(url:string,id: number): Observable<Blob> {
  //   let httpsHeaders = new HttpHeaders({
  //     'timeOutSeconds': '3000'
  //   });
  //   return this.httpClient.get(environment.apiUrl+url,{ observe: "response", responseType: 'blob', headers: httpsHeaders }).pipe(
  //     map((res: HttpResponse<Blob>) => {
  //       return res.body as Blob;
  //     })
  //   );
  // }
}
