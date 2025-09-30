import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './guards/auth.guard';

export const routes: Routes = [
      { 
        path: '',
        loadChildren:()=>import('./login/login.module').then(m=>m.LoginModule),
      },
      {
        path : 'home',
        loadChildren:()=>import('./home/home.module').then(m=>m.HomeModule),
        canActivate: [AuthGuard]
      },
      { path: '**', redirectTo: '' }

     
  
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
