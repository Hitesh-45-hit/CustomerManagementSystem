export class LoginDTO{

    username:string;
    password:string;
    constructor(LoginDTO){
      this.username=LoginDTO.username,
      this.password=LoginDTO.password
    }
}

export class ChangePasswordModel{
  userId: number;
  oldPassword:string;
  newPassword:string;

  constructor(changePasswordModel){
      this.userId = changePasswordModel.userId;
      this.oldPassword = changePasswordModel.oldPassword;
      this.newPassword = changePasswordModel.newPassword;
  }
}