import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const token = localStorage.getItem('accessToken');

  if(!token){
      return next(req);
  }

  const cloneRequest = req.clone({
      setHeaders : {
        Authorization : `Beared ${token}`
      }
  });
  
  return next(cloneRequest);
};
