# 🔍 Quick Debug Steps

## The Problem:
- ✅ API works from terminal (both admin & customer login successful)
- ❌ Angular app shows "Invalid email or password"
- This means Angular is NOT reaching the API or getting different response

## What I Just Added:
1. **Enhanced error logging** in AuthService
2. **catchError** to see exact HTTP errors
3. **Detailed console output** for debugging

## Now Do This:

### 1. Open Browser Console:
- Go to http://localhost:4200
- Press **F12** → **Console tab**
- **Clear console** (Ctrl+L)

### 2. Try Login:
- Email: `customer@example.com`
- Password: `customer123`
- Click login

### 3. Look for These Messages:
```
🔍 AuthService initialized with API URL: http://localhost:5000/api
🔍 AuthService.login called with: {email: "customer@example.com", password: "customer123"}
🔍 Full API URL: http://localhost:5000/api/auth/login
```

### 4. Possible Errors:
**If you see:**
- `❌ AuthService.login error:` → HTTP request failed
- `❌ Error status: 0` → Network/CORS issue
- `❌ Error status: 400` → Bad request
- `❌ Error status: 401` → Unauthorized
- `❌ Error status: 404` → Not found

### 5. Check Network Tab:
- In F12, go to **Network** tab
- Try login again
- Look for `/api/auth/login` request
- Check **Status**, **Headers**, **Response**

## Expected Result:
If everything works, you should see:
```
✅ AuthService.login success: {token: "...", user: {...}}
```

**Please copy and paste exactly what you see in the console!**
