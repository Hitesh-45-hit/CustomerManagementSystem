import { ChangeDetectorRef, Component } from '@angular/core';
import { UntypedFormGroup, UntypedFormBuilder, Validators, FormBuilder, FormGroup } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { LoginDTO } from '../../_models/login';
import { LoginService } from '../../_services/login.service';
import { JwtHelperService } from '@auth0/angular-jwt';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']  // ✅ fix
})
export class LoginComponent {

  form: UntypedFormGroup;
  inputType = 'password';
  visible = false;
  roleId: number;
  constructor(
    private router: Router,
    private fb: UntypedFormBuilder,
    private cd: ChangeDetectorRef,
    private snackbar: MatSnackBar,
    private _loginservice: LoginService,
    private _jwtHelper: JwtHelperService
  ) { }

  ngOnInit(): void {
    debugger;
    console.log("Login component initialized");
    this.form = this.fb.group({
      username: ['',Validators.required],
      password: ['',Validators.required]
    });
  }

  async login() {
    const username = this.form.controls['username'].value;
    const password = this.form.controls['password'].value;
    const user = new LoginDTO({ username: username, password: password });

    await this._loginservice.userLogin(user)
      .subscribe({
        next: (res:any) => {
          this._loginservice.storeToken(res.token);
          const tokenDetails = this._jwtHelper.decodeToken(res.token);
          sessionStorage.setItem('UserId', tokenDetails.UserId);
          sessionStorage.setItem('EmpId', tokenDetails.EmpId);
          sessionStorage.setItem('BranchId',tokenDetails.BranchID);
          sessionStorage.setItem('Role', tokenDetails.Role);
          sessionStorage.setItem('RoleId', tokenDetails.RoleId);

          this.router.navigate(['home/dashboard']);

        },
        error: (e: any) => {
          this.snackbar.open("User Name or Password not Correct ", "", {
            duration: 5000,
            verticalPosition: "top",
        });
      },
    })
  }

  toggleVisibility() {
    if (this.visible) {
      this.inputType = 'password';
      this.visible = false;
      this.cd.markForCheck();
    } else {
      this.inputType = 'text';
      this.visible = true;
      this.cd.markForCheck();
    }
  }

  // onSubmit(): void {
  //     console.log("Login form submitted");
  //   debugger;
  //     this.router.navigate(['/dashboard']);

  // }

}
