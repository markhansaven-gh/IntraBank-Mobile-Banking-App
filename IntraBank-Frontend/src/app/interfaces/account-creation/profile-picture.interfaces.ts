export interface CreateProfilePictureRequest {
  imageURL: string;
}

export interface ProfilePictureResponse {
  profilePicID: string;
  userAccountItBelongsToID: string;
  imageURL: string;
}
