import { Inject, Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { Observable } from 'rxjs';
import { MatSnackBar } from '@angular/material/snack-bar';
import { LoginService } from '../_services/login.service';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {
  constructor(
    @Inject(LoginService) private auth: LoginService,
    private router: Router,
    private snackbar: MatSnackBar
  ) {}
  canActivate(): boolean {
    const token = this.auth.getToken();
    if(!token) {
      this.snackbar.open("Please Login First", "", {
        duration: 5000,
        verticalPosition: "top"
      });
      this.router.navigate(['']);
      return false;
    }
    return true;
  }
  
}
